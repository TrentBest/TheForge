using System.Text.Json;

namespace TheSingularityWorkshop.Forge;

/// <summary>
/// Serializes a Forge-owned revisioned draft document independently of the portable
/// Experience artifact and MicroBundle runtime payload formats. Typed editor values are
/// embedded as their own versioned documents; they are not encoded into opaque configuration.
/// Deserialization restores the saved value tree but cannot revalidate it against a
/// MicroBundle schema that is not embedded in this document. Storage, atomic file writes,
/// provenance, and schema revalidation remain caller/workflow responsibilities.
/// </summary>
public static class ForgeExperienceDraftSerializer
{
    public const string FormatId = "thesingularityworkshop.forge-draft";
    public const int CurrentSchemaVersion = 1;

    public static byte[] Serialize(ForgeExperienceDraft draft)
    {
        ArgumentNullException.ThrowIfNull(draft);

        var baseline = ForgeExperienceArtifactSerializer.Serialize(draft.GetBaselineExperienceSnapshot());
        var current = ForgeExperienceArtifactSerializer.Serialize(draft.GetOpaqueExperienceSnapshot());
        var values = draft.GetAllFieldValuesSnapshot();

        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            writer.WriteString("format", FormatId);
            writer.WriteNumber("schemaVersion", CurrentSchemaVersion);
            writer.WriteNumber("revision", draft.Revision);
            writer.WriteBase64String("baselineArtifact", baseline);
            writer.WriteBase64String("currentArtifact", current);
            writer.WritePropertyName("typedValues");
            writer.WriteStartArray();
            foreach (var bundle in values)
            {
                var descriptor = draft.MicroBundles.Single(x => x.Descriptor.Id == bundle.Key).Descriptor;
                writer.WriteStartObject();
                writer.WriteNumber("bundleId", bundle.Key);
                writer.WriteString("bundleVersion", descriptor.Version);
                writer.WritePropertyName("fields");
                writer.WriteStartArray();
                foreach (var field in bundle.Value)
                {
                    writer.WriteStartObject();
                    writer.WriteString("name", field.Key);
                    writer.WriteString(
                        "document",
                        Convert.ToBase64String(ForgeFieldValueSerializer.Serialize(field.Value)));
                    writer.WriteEndObject();
                }
                writer.WriteEndArray();
                writer.WriteEndObject();
            }
            writer.WriteEndArray();
            writer.WriteEndObject();
        }

        return stream.ToArray();
    }

    public static ForgeExperienceDraft Deserialize(ReadOnlyMemory<byte> utf8Json)
    {
        if (utf8Json.IsEmpty)
            throw new ArgumentException("Draft document cannot be empty.", nameof(utf8Json));

        using var document = JsonDocument.Parse(utf8Json);
        RejectDuplicateProperties(document.RootElement);

        var root = document.RootElement;
        RequireObject(root, "The draft document must be a JSON object.");
        RequireExactProperties(
            root, "format", "schemaVersion", "revision", "baselineArtifact", "currentArtifact", "typedValues");

        var format = RequiredProperty(root, "format");
        if (format.ValueKind != JsonValueKind.String ||
            !string.Equals(format.GetString(), FormatId, StringComparison.Ordinal))
            throw new NotSupportedException("The Forge draft document format is not supported.");

        var schemaVersion = RequiredProperty(root, "schemaVersion");
        if (!schemaVersion.TryGetInt32(out var version) || version != CurrentSchemaVersion)
            throw new NotSupportedException("The Forge draft document schema version is not supported.");

        var revisionElement = RequiredProperty(root, "revision");
        if (!revisionElement.TryGetInt64(out var revision) || revision < 0)
            throw new JsonException("Draft revision must be a non-negative Int64 value.");

        var baselineBytes = ReadBase64(root, "baselineArtifact");
        var currentBytes = ReadBase64(root, "currentArtifact");
        var baseline = ForgeExperienceArtifactSerializer.Deserialize(baselineBytes);
        var current = ForgeExperienceArtifactSerializer.Deserialize(currentBytes);

        var typedValuesElement = RequiredProperty(root, "typedValues");
        if (typedValuesElement.ValueKind != JsonValueKind.Array)
            throw new JsonException("typedValues must be an array.");

        var currentBundles = current.MicroBundles.ToDictionary(x => x.Descriptor.Id);
        var typedValues = new Dictionary<ulong, IReadOnlyDictionary<string, ForgeFieldValue>>();
        foreach (var bundleElement in typedValuesElement.EnumerateArray())
        {
            RequireObject(bundleElement, "A typed-values bundle entry must be an object.");
            RequireExactProperties(bundleElement, "bundleId", "bundleVersion", "fields");

            var bundleIdElement = RequiredProperty(bundleElement, "bundleId");
            if (!bundleIdElement.TryGetUInt64(out var bundleId) || bundleId == 0)
                throw new JsonException("A typed-values bundle entry must have a non-zero UInt64 bundleId.");

            var bundleVersionElement = RequiredProperty(bundleElement, "bundleVersion");
            if (bundleVersionElement.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(bundleVersionElement.GetString()))
                throw new JsonException("A typed-values bundle entry must have a non-empty bundleVersion.");
            if (!currentBundles.TryGetValue(bundleId, out var currentBundle) ||
                !string.Equals(currentBundle.Descriptor.Version, bundleVersionElement.GetString(), StringComparison.Ordinal))
                throw new JsonException($"Typed editor values do not match the current MicroBundle {bundleId} version.");

            var fieldsElement = RequiredProperty(bundleElement, "fields");
            if (fieldsElement.ValueKind != JsonValueKind.Array)
                throw new JsonException("A typed-values fields member must be an array.");

            var fields = new Dictionary<string, ForgeFieldValue>(StringComparer.Ordinal);
            foreach (var fieldElement in fieldsElement.EnumerateArray())
            {
                RequireObject(fieldElement, "A typed field entry must be an object.");
                RequireExactProperties(fieldElement, "name", "document");

                var nameElement = RequiredProperty(fieldElement, "name");
                if (nameElement.ValueKind != JsonValueKind.String ||
                    string.IsNullOrWhiteSpace(nameElement.GetString()))
                    throw new JsonException("A typed field entry must have a non-empty name.");

                var encodedValue = RequiredProperty(fieldElement, "document");
                if (encodedValue.ValueKind != JsonValueKind.String)
                    throw new JsonException("A typed field entry document must be a Base64 string.");

                var valueDocument = DecodeCanonicalBase64(encodedValue.GetString()!, "typed field value");
                var value = ForgeFieldValueSerializer.Deserialize(valueDocument);
                if (!fields.TryAdd(nameElement.GetString()!, value))
                    throw new JsonException($"Duplicate typed field name '{nameElement.GetString()}'.");

            }

            if (fields.Count == 0)
                throw new JsonException("A typed-values bundle entry must contain at least one field.");

            if (!typedValues.TryAdd(
                    bundleId,
                    new System.Collections.ObjectModel.ReadOnlyDictionary<string, ForgeFieldValue>(fields)))
                throw new JsonException($"Duplicate typed-values entry for MicroBundle {bundleId}.");
        }

        try
        {
            return ForgeExperienceDraft.Restore(baseline, current, revision, typedValues);
        }
        catch (ArgumentException exception)
        {
            throw new JsonException("The Forge draft document contains inconsistent Experience or MicroBundle identities.", exception);
        }
    }

    private static byte[] ReadBase64(JsonElement root, string name)
    {
        var element = RequiredProperty(root, name);
        if (element.ValueKind != JsonValueKind.String)
            throw new JsonException($"'{name}' must be a Base64 string.");
        return DecodeCanonicalBase64(element.GetString()!, name);
    }

    private static byte[] DecodeCanonicalBase64(string encoded, string member)
    {
        try
        {
            var bytes = Convert.FromBase64String(encoded);
            if (!string.Equals(Convert.ToBase64String(bytes), encoded, StringComparison.Ordinal))
                throw new JsonException($"'{member}' must use canonical Base64 encoding.");
            return bytes;
        }
        catch (FormatException exception)
        {
            throw new JsonException($"'{member}' contains invalid Base64 data.", exception);
        }
    }

    private static JsonElement RequiredProperty(JsonElement element, string name)
    {
        if (!element.TryGetProperty(name, out var property))
            throw new JsonException($"Required property '{name}' is missing.");
        return property;
    }

    private static void RequireObject(JsonElement element, string message)
    {
        if (element.ValueKind != JsonValueKind.Object)
            throw new JsonException(message);
    }

    private static void RequireExactProperties(JsonElement element, params string[] expected)
    {
        var actual = element.EnumerateObject().Select(property => property.Name).ToArray();
        if (actual.Length != expected.Length ||
            expected.Any(name => !actual.Contains(name, StringComparer.Ordinal)))
            throw new JsonException("The draft document contains missing or unknown properties.");
    }

    private static void RejectDuplicateProperties(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                if (!names.Add(property.Name))
                    throw new JsonException($"Duplicate JSON property '{property.Name}' is not allowed.");
                RejectDuplicateProperties(property.Value);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
                RejectDuplicateProperties(item);
        }
    }
}
