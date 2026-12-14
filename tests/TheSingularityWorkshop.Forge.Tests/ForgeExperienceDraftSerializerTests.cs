using System.Text;
using System.Text.Json;
using TheSingularityWorkshop.Forge;
using TheSingularityWorkshop.MicroBundleDomain;
using Xunit;

namespace TheSingularityWorkshop.Forge.Tests;

public sealed class ForgeExperienceDraftSerializerTests
{
    [Fact]
    public void RoundTripPreservesBaselineCurrentStateRevisionAndTypedValues()
    {
        var source = new ForgeExperience(8100, "Original", [1, 4]);
        source.AddMicroBundle(8200, "1.2.0", configuration: new byte[] { 1, 2, 3 });
        var draft = new ForgeExperienceDraft(source);
        draft.SetName("Edited Experience");
        draft.SetOntology([4, 8, 15]);
        Assert.True(draft.SetConfiguration(8200, new byte[] { 9, 8, 7 }));

        var definition = new MicroBundleDefinition(
            "Example",
            new MicroBundleDescriptor(8200, "1.2.0"),
            [
                new MicroBundleField(
                    "Settings",
                    MicroBundleFieldKind.Object,
                    children: [new MicroBundleField("Count", MicroBundleFieldKind.Integer, 1, 0, 10)])
            ]);
        var edit = draft.TrySetFieldValue(
            8200, definition, new[] { "Settings", "Count" }, ForgeFieldValue.FromInteger(7));
        Assert.True(edit.IsAccepted);
        Assert.True(edit.HasChanged);

        var bytes = ForgeExperienceDraftSerializer.Serialize(draft);
        var restored = ForgeExperienceDraftSerializer.Deserialize(bytes);

        Assert.Equal(source.Id, restored.Id);
        Assert.Equal("Edited Experience", restored.Name);
        Assert.Equal(new[] { 4, 8, 15 }, restored.Ontology);
        Assert.Equal(draft.Revision, restored.Revision);
        Assert.True(restored.IsModified);
        var bundle = Assert.Single(restored.MicroBundles);
        Assert.Equal(8200UL, bundle.Descriptor.Id);
        Assert.Equal("1.2.0", bundle.Descriptor.Version);
        Assert.Equal(new byte[] { 9, 8, 7 }, bundle.Configuration.ToArray());
        Assert.Equal(7L, restored.GetFieldValues(8200)["Settings"].Children["Count"].IntegerValue);
        Assert.Equal(bytes, ForgeExperienceDraftSerializer.Serialize(restored));
    }

    [Fact]
    public void CleanDraftRoundTripsWithoutBecomingModified()
    {
        var source = new ForgeExperience(8101, "Unchanged");
        source.AddMicroBundle(8201, "1.0.0");
        var restored = ForgeExperienceDraftSerializer.Deserialize(
            ForgeExperienceDraftSerializer.Serialize(new ForgeExperienceDraft(source)));

        Assert.Equal(0L, restored.Revision);
        Assert.False(restored.IsModified);
        Assert.Equal(source.Name, restored.Name);
        Assert.Equal(source.MicroBundles.Count, restored.MicroBundles.Count);
    }

    [Fact]
    public void RevertedDraftPreservesMonotonicRevisionAndUnmodifiedBaselineState()
    {
        var source = new ForgeExperience(8102, "Baseline");
        var draft = new ForgeExperienceDraft(source);
        draft.SetName("Temporary");
        draft.SetName("Baseline");

        var restored = ForgeExperienceDraftSerializer.Deserialize(
            ForgeExperienceDraftSerializer.Serialize(draft));

        Assert.Equal(2L, restored.Revision);
        Assert.False(restored.IsModified);
    }

    [Fact]
    public void DeserializerRejectsUnsupportedVersionUnknownMembersAndDuplicateProperties()
    {
        var json = Encoding.UTF8.GetString(ForgeExperienceDraftSerializer.Serialize(
            new ForgeExperienceDraft(new ForgeExperience(8103, "Strict"))));

        Assert.Throws<NotSupportedException>(() => ForgeExperienceDraftSerializer.Deserialize(
            Encoding.UTF8.GetBytes(json.Replace("\"schemaVersion\":1", "\"schemaVersion\":2", StringComparison.Ordinal))));

        var unknown = json.Insert(json.LastIndexOf('}'), ",\"unexpected\":true");
        Assert.Throws<JsonException>(() => ForgeExperienceDraftSerializer.Deserialize(Encoding.UTF8.GetBytes(unknown)));

        var duplicate = json.Replace("\"revision\":0,", "\"revision\":0,\"revision\":0,", StringComparison.Ordinal);
        Assert.Throws<JsonException>(() => ForgeExperienceDraftSerializer.Deserialize(Encoding.UTF8.GetBytes(duplicate)));
    }

    [Fact]
    public void DeserializerRejectsDuplicateFieldEntries()
    {
        var source = new ForgeExperience(8104, "Duplicate typed values");
        source.AddMicroBundle(8204, "1.0.0");
        var draft = new ForgeExperienceDraft(source);
        var definition = new MicroBundleDefinition(
            "Example",
            new MicroBundleDescriptor(8204, "1.0.0"),
            [new MicroBundleField("Count", MicroBundleFieldKind.Integer, 1, 0, 10)]);
        draft.TrySetFieldValue(8204, definition, "Count", ForgeFieldValue.FromInteger(3));
        var json = Encoding.UTF8.GetString(ForgeExperienceDraftSerializer.Serialize(draft));

        // Duplicate the complete typed field entry inside the fields array.
        var typedStart = json.IndexOf("\"typedValues\":[", StringComparison.Ordinal);
        var fieldsStart = json.IndexOf("\"fields\":[", typedStart, StringComparison.Ordinal);
        var entryStart = json.IndexOf('{', fieldsStart);
        var entryEnd = json.IndexOf('}', entryStart) + 1;
        var entry = json[entryStart..entryEnd];
        var duplicateField = json.Insert(entryEnd, "," + entry);

        Assert.Throws<JsonException>(() =>
            ForgeExperienceDraftSerializer.Deserialize(Encoding.UTF8.GetBytes(duplicateField)));
    }

    [Fact]
    public void DeserializerRejectsTypedValuesBoundToAnotherMicroBundleVersion()
    {
        var source = new ForgeExperience(8106, "Bundle version");
        source.AddMicroBundle(8206, "1.0.0");
        var draft = new ForgeExperienceDraft(source);
        var definition = new MicroBundleDefinition(
            "Example",
            new MicroBundleDescriptor(8206, "1.0.0"),
            [new MicroBundleField("Count", MicroBundleFieldKind.Integer, 1, 0, 10)]);
        draft.TrySetFieldValue(8206, definition, "Count", ForgeFieldValue.FromInteger(3));
        var json = Encoding.UTF8.GetString(ForgeExperienceDraftSerializer.Serialize(draft))
            .Replace("\"bundleVersion\":\"1.0.0\"", "\"bundleVersion\":\"2.0.0\"", StringComparison.Ordinal);

        Assert.Throws<JsonException>(() =>
            ForgeExperienceDraftSerializer.Deserialize(Encoding.UTF8.GetBytes(json)));
    }

    [Fact]
    public void DeserializerRejectsTypedValuesForBundlesOutsideCurrentExperience()
    {
        var source = new ForgeExperience(8105, "Bundle identity");
        source.AddMicroBundle(8205, "1.0.0");
        var draft = new ForgeExperienceDraft(source);
        var definition = new MicroBundleDefinition(
            "Example",
            new MicroBundleDescriptor(8205, "1.0.0"),
            [new MicroBundleField("Count", MicroBundleFieldKind.Integer, 1, 0, 10)]);
        draft.TrySetFieldValue(8205, definition, "Count", ForgeFieldValue.FromInteger(3));
        var json = Encoding.UTF8.GetString(ForgeExperienceDraftSerializer.Serialize(draft))
            .Replace("\"bundleId\":8205", "\"bundleId\":9999", StringComparison.Ordinal);

        Assert.Throws<JsonException>(() =>
            ForgeExperienceDraftSerializer.Deserialize(Encoding.UTF8.GetBytes(json)));
    }

    [Fact]
    public void DeserializerRejectsEmptyAndNonObjectDocuments()
    {
        Assert.Throws<ArgumentException>(() =>
            ForgeExperienceDraftSerializer.Deserialize(ReadOnlyMemory<byte>.Empty));
        Assert.Throws<JsonException>(() =>
            ForgeExperienceDraftSerializer.Deserialize(Encoding.UTF8.GetBytes("[]")));
    }
}
