using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.Forge;

/// <summary>
/// Mutable, in-memory authoring draft copied from an Experience.
/// Each accepted semantic edit advances <see cref="Revision"/>. Reverting all
/// semantic differences restores <see cref="IsModified"/> to false, but does not
/// rewind the revision counter, so preview results can still be scoped safely.
/// This type does not itself represent a published artifact or implement publication.
/// </summary>
public sealed class ForgeExperienceDraft
{
    private readonly ulong _id;
    private readonly List<int> _ontology;
    private readonly List<ForgeMicroBundle> _bundles = [];
    private readonly Dictionary<ulong, Dictionary<string, ForgeFieldValue>> _fieldValues = [];
    private readonly DraftBaseline _baseline;
    private string _name;

    public ForgeExperienceDraft(ForgeExperience source)
    {
        ArgumentNullException.ThrowIfNull(source);

        _id = source.Id;
        _name = source.Name;
        _ontology = source.Ontology.ToList();
        _bundles.AddRange(source.MicroBundles.Select(CloneBundle));
        _baseline = DraftBaseline.Capture(_name, _ontology, _bundles, _fieldValues);
    }

    public ulong Id => _id;

    public string Name => _name;

    public IReadOnlyList<int> Ontology => _ontology.AsReadOnly();

    public IReadOnlyList<ForgeMicroBundle> MicroBundles => _bundles.AsReadOnly();

    /// <summary>
    /// Monotonically increasing revision of accepted semantic edits in this draft.
    /// No-op edits do not advance the revision; reverting an edit does.
    /// </summary>
    public long Revision { get; private set; }

    /// <summary>
    /// True when the current semantic content differs from the copied baseline.
    /// This is not yet a publication-readiness or validation result.
    /// </summary>
    public bool IsModified => !_baseline.Matches(_name, _ontology, _bundles, _fieldValues);

    public bool SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("An Experience name is required.", nameof(name));

        if (string.Equals(_name, name, StringComparison.Ordinal))
            return false;

        _name = name;
        AdvanceRevision();
        return true;
    }

    public bool SetOntology(IEnumerable<int> ontology)
    {
        ArgumentNullException.ThrowIfNull(ontology);
        var values = ontology.ToArray();

        if (_ontology.SequenceEqual(values))
            return false;

        _ontology.Clear();
        _ontology.AddRange(values);
        AdvanceRevision();
        return true;
    }

    public ForgeMicroBundle AddMicroBundle(
        ulong bundleId,
        string version,
        IEnumerable<MicroBundleDependency>? dependencies = null,
        IEnumerable<MicroBundleProvider>? providers = null,
        ReadOnlyMemory<byte> configuration = default)
    {
        if (_bundles.Any(x => x.Descriptor.Id == bundleId))
            throw new InvalidOperationException($"MicroBundle {bundleId} is already part of draft Experience {_id}.");

        var descriptor = new MicroBundleDescriptor(bundleId, version, dependencies, providers);
        var bundle = new ForgeMicroBundle(descriptor, configuration.ToArray());
        _bundles.Add(bundle);
        AdvanceRevision();
        return bundle;
    }

    public bool RemoveMicroBundle(ulong bundleId)
    {
        var index = _bundles.FindIndex(x => x.Descriptor.Id == bundleId);
        if (index < 0)
            return false;

        _bundles.RemoveAt(index);
        _fieldValues.Remove(bundleId);
        AdvanceRevision();
        return true;
    }

    /// <summary>
    /// Replaces the opaque configuration payload for a MicroBundle. This byte-level
    /// path remains separate from typed field values until a compatible codec exists.
    /// </summary>
    public bool SetConfiguration(ulong bundleId, ReadOnlyMemory<byte> configuration)
    {
        var index = _bundles.FindIndex(x => x.Descriptor.Id == bundleId);
        if (index < 0)
            throw new KeyNotFoundException($"MicroBundle {bundleId} is not part of draft Experience {_id}.");

        var current = _bundles[index];
        var replacement = configuration.ToArray();
        if (current.Configuration.Span.SequenceEqual(replacement))
            return false;

        _bundles[index] = current with { Configuration = replacement };
        AdvanceRevision();
        return true;
    }

    /// <summary>
    /// Attempts to accept a typed value for one top-level field of a MicroBundle.
    /// The supplied definition must match the exact MicroBundle ID and version in
    /// this draft. Rejected edits do not change values, IsModified, or Revision.
    /// Typed values remain editor-only until a compatible payload codec is supplied.
    /// </summary>
    public ForgeFieldEditResult TrySetFieldValue(
        ulong bundleId,
        MicroBundleDefinition definition,
        string fieldName,
        ForgeFieldValue value) =>
        TrySetFieldValue(bundleId, definition, new[] { fieldName }, value);

    /// <summary>
    /// Attempts to accept a typed value at an exact nested schema path. The path is
    /// a sequence of field names rather than a dotted string, so field names may
    /// contain dots without becoming ambiguous. The stored editor value remains a
    /// top-level object tree and is validated before the draft is mutated.
    /// </summary>
    public ForgeFieldEditResult TrySetFieldValue(
        ulong bundleId,
        MicroBundleDefinition definition,
        IReadOnlyList<string> fieldPath,
        ForgeFieldValue value)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(fieldPath);
        ArgumentNullException.ThrowIfNull(value);
        if (fieldPath.Count == 0 || fieldPath.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("A non-empty field path is required.", nameof(fieldPath));

        var displayPath = string.Join(".", fieldPath);
        var bundle = _bundles.SingleOrDefault(x => x.Descriptor.Id == bundleId);
        if (bundle is null)
            return ForgeFieldEditResult.Rejected(new ForgeFieldValueDiagnostic("bundle-not-in-draft", displayPath,
                $"MicroBundle {bundleId} is not part of draft Experience {_id}."));

        if (definition.Id != bundle.Descriptor.Id ||
            !string.Equals(definition.Version, bundle.Descriptor.Version, StringComparison.Ordinal))
        {
            return ForgeFieldEditResult.Rejected(new ForgeFieldValueDiagnostic("schema-identity-mismatch", displayPath,
                $"The supplied schema identity/version does not match MicroBundle {bundleId} at version '{bundle.Descriptor.Version}'."));
        }

        IReadOnlyList<MicroBundleField> candidates = definition.Fields;
        MicroBundleField? target = null;
        for (var index = 0; index < fieldPath.Count; index++)
        {
            var segment = fieldPath[index];
            var matches = candidates.Where(x => string.Equals(x.Name, segment, StringComparison.Ordinal)).ToArray();
            if (matches.Length == 0)
                return ForgeFieldEditResult.Rejected(new ForgeFieldValueDiagnostic("unknown-field", displayPath,
                    $"Field path '{displayPath}' is not declared by MicroBundle {bundleId}'s schema."));
            if (matches.Length > 1)
                return ForgeFieldEditResult.Rejected(new ForgeFieldValueDiagnostic("duplicate-schema-field", displayPath,
                    $"Schema path '{displayPath}' is ambiguous because '{segment}' is declared more than once."));

            target = matches[0];
            if (index < fieldPath.Count - 1)
            {
                if (target.Kind != MicroBundleFieldKind.Object)
                    return ForgeFieldEditResult.Rejected(new ForgeFieldValueDiagnostic("field-path-not-object", displayPath,
                        $"Field '{segment}' is not an object and cannot contain another path segment."));
                candidates = target.Children;
            }
        }

        var rootSchema = definition.Fields.Single(x => string.Equals(x.Name, fieldPath[0], StringComparison.Ordinal));
        var existingRoot = _fieldValues.TryGetValue(bundleId, out var currentValues) &&
                           currentValues.TryGetValue(fieldPath[0], out var currentRoot)
            ? currentRoot
            : null;
        var replacement = fieldPath.Count == 1
            ? value
            : SetNestedValue(existingRoot, fieldPath, 1, value);

        var diagnostics = ForgeFieldValueValidator.Validate(rootSchema, replacement, fieldPath[0]);
        if (diagnostics.Count > 0)
            return ForgeFieldEditResult.Rejected(diagnostics);

        if (existingRoot is not null && ValueEquals(existingRoot, replacement))
            return ForgeFieldEditResult.AcceptedWithoutChange();

        if (!_fieldValues.TryGetValue(bundleId, out var values))
        {
            values = new Dictionary<string, ForgeFieldValue>(StringComparer.Ordinal);
            _fieldValues.Add(bundleId, values);
        }

        values[fieldPath[0]] = replacement;
        AdvanceRevision();
        return ForgeFieldEditResult.AcceptedWithChange();
    }

    private static ForgeFieldValue SetNestedValue(
        ForgeFieldValue? current,
        IReadOnlyList<string> path,
        int index,
        ForgeFieldValue replacement)
    {
        var children = current?.Kind == ForgeFieldValueKind.Object
            ? new Dictionary<string, ForgeFieldValue>(current.Children, StringComparer.Ordinal)
            : new Dictionary<string, ForgeFieldValue>(StringComparer.Ordinal);

        if (index == path.Count - 1)
        {
            children[path[index]] = replacement;
        }
        else
        {
            children.TryGetValue(path[index], out var existingChild);
            children[path[index]] = SetNestedValue(existingChild, path, index + 1, replacement);
        }

        return ForgeFieldValue.FromObject(children);
    }

    /// <summary>
    /// Removes an accepted typed field edit. Clearing an absent value is a no-op.
    /// A successful clear advances the revision, even when it restores the baseline.
    /// </summary>
    public bool ClearFieldValue(ulong bundleId, string fieldName) =>
        ClearFieldValue(bundleId, new[] { fieldName });

    /// <summary>
    /// Removes a typed edit at an exact nested schema path. Empty parent objects are
    /// pruned so clearing the last edited child restores the omitted-field state.
    /// Clearing an absent path is a no-op; a successful clear advances the revision.
    /// </summary>
    public bool ClearFieldValue(ulong bundleId, IReadOnlyList<string> fieldPath)
    {
        ArgumentNullException.ThrowIfNull(fieldPath);
        if (fieldPath.Count == 0 || fieldPath.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("A non-empty field path is required.", nameof(fieldPath));
        if (!_bundles.Any(x => x.Descriptor.Id == bundleId))
            throw new KeyNotFoundException($"MicroBundle {bundleId} is not part of draft Experience {_id}.");
        if (!_fieldValues.TryGetValue(bundleId, out var values) ||
            !values.TryGetValue(fieldPath[0], out var root))
            return false;

        if (fieldPath.Count == 1)
        {
            values.Remove(fieldPath[0]);
        }
        else
        {
            if (!TryRemoveNestedValue(root, fieldPath, 1, out var replacement))
                return false;

            if (replacement is null)
                values.Remove(fieldPath[0]);
            else
                values[fieldPath[0]] = replacement;
        }

        if (values.Count == 0)
            _fieldValues.Remove(bundleId);

        AdvanceRevision();
        return true;
    }

    private static bool TryRemoveNestedValue(
        ForgeFieldValue current,
        IReadOnlyList<string> path,
        int index,
        out ForgeFieldValue? replacement)
    {
        replacement = current;
        if (current.Kind != ForgeFieldValueKind.Object ||
            !current.Children.TryGetValue(path[index], out var child))
            return false;

        var children = new Dictionary<string, ForgeFieldValue>(current.Children, StringComparer.Ordinal);
        if (index == path.Count - 1)
        {
            children.Remove(path[index]);
        }
        else
        {
            if (!TryRemoveNestedValue(child, path, index + 1, out var updatedChild))
                return false;

            if (updatedChild is null)
                children.Remove(path[index]);
            else
                children[path[index]] = updatedChild;
        }

        replacement = children.Count == 0 ? null : ForgeFieldValue.FromObject(children);
        return true;
    }

    /// <summary>
    /// Returns a detached read-only snapshot of typed editor values for a MicroBundle.
    /// These values are not runtime configuration bytes.
    /// </summary>
    public IReadOnlyDictionary<string, ForgeFieldValue> GetFieldValues(ulong bundleId)
    {
        if (!_bundles.Any(x => x.Descriptor.Id == bundleId))
            throw new KeyNotFoundException($"MicroBundle {bundleId} is not part of draft Experience {_id}.");

        var copy = _fieldValues.TryGetValue(bundleId, out var values)
            ? new Dictionary<string, ForgeFieldValue>(values, StringComparer.Ordinal)
            : new Dictionary<string, ForgeFieldValue>(StringComparer.Ordinal);
        return new System.Collections.ObjectModel.ReadOnlyDictionary<string, ForgeFieldValue>(copy);
    }

    /// <summary>
    /// Produces a detached editor-time Experience snapshot. If typed edits exist, an
    /// exact ID/version codec must be available for each affected MicroBundle.
    /// Codec implementations own payload encoding and merge semantics.
    /// </summary>
    public ForgeExperience ToExperience(
        IForgeMicroBundleConfigurationCodecResolver? codecResolver = null)
    {
        var experience = new ForgeExperience(_id, _name, _ontology);
        foreach (var bundle in _bundles)
        {
            var configuration = bundle.Configuration;
            if (_fieldValues.TryGetValue(bundle.Descriptor.Id, out var values) && values.Count > 0)
            {
                if (codecResolver is null ||
                    !codecResolver.TryGetCodec(bundle.Descriptor.Id, bundle.Descriptor.Version, out var codec) ||
                    codec is null)
                {
                    throw new InvalidOperationException(
                        $"No configuration codec is registered for MicroBundle {bundle.Descriptor.Id} version '{bundle.Descriptor.Version}'. Typed edits cannot be compiled into runtime payload bytes.");
                }

                if (codec.MicroBundleId != bundle.Descriptor.Id ||
                    !string.Equals(codec.MicroBundleVersion, bundle.Descriptor.Version, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        $"The resolved codec identity/version does not match MicroBundle {bundle.Descriptor.Id} version '{bundle.Descriptor.Version}'.");
                }

                var detachedValues = new System.Collections.ObjectModel.ReadOnlyDictionary<string, ForgeFieldValue>(
                    new Dictionary<string, ForgeFieldValue>(values, StringComparer.Ordinal));
                configuration = codec.Encode(detachedValues, configuration).ToArray();
            }

            experience.AddMicroBundle(
                bundle.Descriptor.Id,
                bundle.Descriptor.Version,
                bundle.Descriptor.Dependencies,
                bundle.Descriptor.Providers,
                configuration);
        }

        return experience;
    }

    /// <summary>
    /// Returns the original Experience baseline, excluding editor-only typed overrides.
    /// Used by the Forge-owned draft persistence envelope.
    /// </summary>
    internal ForgeExperience GetBaselineExperienceSnapshot() => _baseline.ToExperience(_id);

    /// <summary>
    /// Returns current authored content with opaque configuration bytes unchanged.
    /// Typed editor overrides are persisted separately from runtime payload bytes.
    /// </summary>
    internal ForgeExperience GetOpaqueExperienceSnapshot()
    {
        var experience = new ForgeExperience(_id, _name, _ontology);
        foreach (var bundle in _bundles)
        {
            experience.AddMicroBundle(
                bundle.Descriptor.Id,
                bundle.Descriptor.Version,
                bundle.Descriptor.Dependencies,
                bundle.Descriptor.Providers,
                bundle.Configuration);
        }

        return experience;
    }

    internal IReadOnlyDictionary<ulong, IReadOnlyDictionary<string, ForgeFieldValue>>
        GetAllFieldValuesSnapshot()
    {
        var snapshot = new Dictionary<ulong, IReadOnlyDictionary<string, ForgeFieldValue>>();
        foreach (var bundleValues in _fieldValues)
        {
            snapshot.Add(
                bundleValues.Key,
                new System.Collections.ObjectModel.ReadOnlyDictionary<string, ForgeFieldValue>(
                    new Dictionary<string, ForgeFieldValue>(bundleValues.Value, StringComparer.Ordinal)));
        }

        return new System.Collections.ObjectModel.ReadOnlyDictionary<
            ulong, IReadOnlyDictionary<string, ForgeFieldValue>>(snapshot);
    }

    internal static ForgeExperienceDraft Restore(
        ForgeExperience baseline,
        ForgeExperience current,
        long revision,
        IReadOnlyDictionary<ulong, IReadOnlyDictionary<string, ForgeFieldValue>> fieldValues)
    {
        ArgumentNullException.ThrowIfNull(baseline);
        ArgumentNullException.ThrowIfNull(current);
        ArgumentNullException.ThrowIfNull(fieldValues);
        if (baseline.Id != current.Id)
            throw new ArgumentException("Baseline and current Experience identities must match.");
        if (revision < 0)
            throw new ArgumentOutOfRangeException(nameof(revision));

        var currentBundleIds = current.MicroBundles.Select(x => x.Descriptor.Id).ToHashSet();
        foreach (var bundleValues in fieldValues)
        {
            if (!currentBundleIds.Contains(bundleValues.Key))
                throw new ArgumentException(
                    $"Typed editor values reference MicroBundle {bundleValues.Key}, which is absent from the current Experience.");
            ArgumentNullException.ThrowIfNull(bundleValues.Value);
            if (bundleValues.Value.Count == 0)
                throw new ArgumentException("Typed editor value entries cannot be empty.");
            if (bundleValues.Value.Any(pair =>
                    string.IsNullOrWhiteSpace(pair.Key) || pair.Value is null))
                throw new ArgumentException("Typed editor values must have non-empty names and non-null values.");
        }

        var draft = new ForgeExperienceDraft(baseline);
        draft._name = current.Name;
        draft._ontology.Clear();
        draft._ontology.AddRange(current.Ontology);
        draft._bundles.Clear();
        draft._bundles.AddRange(current.MicroBundles.Select(CloneBundle));
        foreach (var bundleValues in fieldValues)
        {
            draft._fieldValues.Add(
                bundleValues.Key,
                new Dictionary<string, ForgeFieldValue>(bundleValues.Value, StringComparer.Ordinal));
        }

        draft.Revision = revision;
        if (draft.IsModified && revision == 0)
            throw new ArgumentException("A modified draft must have a non-zero revision.");

        return draft;
    }

    private void AdvanceRevision() => Revision = checked(Revision + 1);

    private static ForgeMicroBundle CloneBundle(ForgeMicroBundle bundle) =>
        new(bundle.Descriptor, bundle.Configuration.ToArray());

    private static bool ValueEquals(ForgeFieldValue left, ForgeFieldValue right)
    {
        if (left.Kind != right.Kind ||
            !string.Equals(left.StringValue, right.StringValue, StringComparison.Ordinal) ||
            left.IntegerValue != right.IntegerValue ||
            left.FloatValue != right.FloatValue ||
            left.BooleanValue != right.BooleanValue ||
            left.Children.Count != right.Children.Count)
            return false;

        foreach (var child in left.Children)
        {
            if (!right.Children.TryGetValue(child.Key, out var other) || !ValueEquals(child.Value, other))
                return false;
        }

        return true;
    }

    private sealed class DraftBaseline
    {
        private readonly string _name;
        private readonly int[] _ontology;
        private readonly ForgeMicroBundle[] _bundles;
        private readonly Dictionary<ulong, Dictionary<string, ForgeFieldValue>> _fieldValues;

        private DraftBaseline(string name, int[] ontology, ForgeMicroBundle[] bundles,
            Dictionary<ulong, Dictionary<string, ForgeFieldValue>> fieldValues)
        {
            _name = name;
            _ontology = ontology;
            _bundles = bundles;
            _fieldValues = fieldValues;
        }

        private static Dictionary<ulong, Dictionary<string, ForgeFieldValue>> CloneFieldValues(
            IReadOnlyDictionary<ulong, Dictionary<string, ForgeFieldValue>> source) => source.ToDictionary(
                pair => pair.Key,
                pair => new Dictionary<string, ForgeFieldValue>(pair.Value, StringComparer.Ordinal));

        public static DraftBaseline Capture(
            string name,
            IEnumerable<int> ontology,
            IEnumerable<ForgeMicroBundle> bundles,
            IReadOnlyDictionary<ulong, Dictionary<string, ForgeFieldValue>> fieldValues) =>
            new(name, ontology.ToArray(), bundles.Select(CloneBundle).ToArray(), CloneFieldValues(fieldValues));

        public ForgeExperience ToExperience(ulong id)
        {
            var experience = new ForgeExperience(id, _name, _ontology);
            foreach (var bundle in _bundles)
            {
                experience.AddMicroBundle(
                    bundle.Descriptor.Id,
                    bundle.Descriptor.Version,
                    bundle.Descriptor.Dependencies,
                    bundle.Descriptor.Providers,
                    bundle.Configuration);
            }

            return experience;
        }

        public bool Matches(
            string name,
            IReadOnlyList<int> ontology,
            IReadOnlyList<ForgeMicroBundle> bundles,
            IReadOnlyDictionary<ulong, Dictionary<string, ForgeFieldValue>> fieldValues)
        {
            if (!string.Equals(_name, name, StringComparison.Ordinal) ||
                !_ontology.SequenceEqual(ontology) ||
                _bundles.Length != bundles.Count ||
                !FieldValuesMatch(_fieldValues, fieldValues))
                return false;

            for (var i = 0; i < _bundles.Length; i++)
            {
                var left = _bundles[i];
                var right = bundles[i];

                if (left.Descriptor.Id != right.Descriptor.Id ||
                    !string.Equals(left.Descriptor.Version, right.Descriptor.Version, StringComparison.Ordinal) ||
                    !left.Descriptor.Dependencies.SequenceEqual(right.Descriptor.Dependencies) ||
                    !left.Descriptor.Providers.SequenceEqual(right.Descriptor.Providers) ||
                    !left.Configuration.Span.SequenceEqual(right.Configuration.Span))
                    return false;
            }

            return true;
        }

        private static bool FieldValuesMatch(
            IReadOnlyDictionary<ulong, Dictionary<string, ForgeFieldValue>> left,
            IReadOnlyDictionary<ulong, Dictionary<string, ForgeFieldValue>> right)
        {
            if (left.Count != right.Count)
                return false;

            foreach (var bundle in left)
            {
                if (!right.TryGetValue(bundle.Key, out var other) || bundle.Value.Count != other.Count)
                    return false;
                foreach (var field in bundle.Value)
                {
                    if (!other.TryGetValue(field.Key, out var value) || !ValueEquals(field.Value, value))
                        return false;
                }
            }

            return true;
        }
    }
}

public sealed record ForgeFieldEditResult(bool IsAccepted, bool HasChanged,
    IReadOnlyList<ForgeFieldValueDiagnostic> Diagnostics)
{
    internal static ForgeFieldEditResult Rejected(params ForgeFieldValueDiagnostic[] diagnostics) =>
        Rejected((IReadOnlyList<ForgeFieldValueDiagnostic>)diagnostics);

    internal static ForgeFieldEditResult Rejected(IReadOnlyList<ForgeFieldValueDiagnostic> diagnostics) =>
        new(false, false, Array.AsReadOnly(diagnostics.ToArray()));

    internal static ForgeFieldEditResult AcceptedWithoutChange() =>
        new(true, false, Array.Empty<ForgeFieldValueDiagnostic>());

    internal static ForgeFieldEditResult AcceptedWithChange() =>
        new(true, true, Array.Empty<ForgeFieldValueDiagnostic>());
}
