using System.Text;
using System.Text.Json;
using TheSingularityWorkshop.Forge;
using Xunit;

namespace TheSingularityWorkshop.Forge.Tests;

public sealed class ForgeFieldValueSerializerTests
{
    [Fact]
    public void RoundTripPreservesEveryTypedValueAndNestedObjects()
    {
        var source = ForgeFieldValue.FromObject(
            ("Text", ForgeFieldValue.FromString("hello")),
            ("Count", ForgeFieldValue.FromInteger(long.MaxValue)),
            ("Ratio", ForgeFieldValue.FromFloat(1.25)),
            ("Enabled", ForgeFieldValue.FromBoolean(true)),
            ("Nested", ForgeFieldValue.FromObject(
                ("Negative", ForgeFieldValue.FromInteger(long.MinValue)),
                ("Empty", ForgeFieldValue.FromObject()))));

        var bytes = ForgeFieldValueSerializer.Serialize(source);
        var restored = ForgeFieldValueSerializer.Deserialize(bytes);

        Assert.Equal(source.Kind, restored.Kind);
        Assert.Equal("hello", restored.Children["Text"].StringValue);
        Assert.Equal(long.MaxValue, restored.Children["Count"].IntegerValue);
        Assert.Equal(1.25, restored.Children["Ratio"].FloatValue);
        Assert.True(restored.Children["Enabled"].BooleanValue);
        Assert.Equal(long.MinValue, restored.Children["Nested"].Children["Negative"].IntegerValue);
        Assert.Empty(restored.Children["Nested"].Children["Empty"].Children);
        Assert.Equal(bytes, ForgeFieldValueSerializer.Serialize(restored));
    }

    [Fact]
    public void SerializationIsDeterministicForAnUnchangedValueTree()
    {
        var value = ForgeFieldValue.FromObject(
            ("zeta", ForgeFieldValue.FromString("last")),
            ("alpha", ForgeFieldValue.FromBoolean(false)));

        Assert.Equal(ForgeFieldValueSerializer.Serialize(value), ForgeFieldValueSerializer.Serialize(value));
    }

    [Fact]
    public void DeserializerRejectsUnsupportedFormatAndVersion()
    {
        var json = Encoding.UTF8.GetString(ForgeFieldValueSerializer.Serialize(ForgeFieldValue.FromString("x")));

        Assert.Throws<NotSupportedException>(() => ForgeFieldValueSerializer.Deserialize(
            Encoding.UTF8.GetBytes(json.Replace(ForgeFieldValueSerializer.FormatId, "other", StringComparison.Ordinal))));
        Assert.Throws<NotSupportedException>(() => ForgeFieldValueSerializer.Deserialize(
            Encoding.UTF8.GetBytes(json.Replace("\"schemaVersion\":1", "\"schemaVersion\":2", StringComparison.Ordinal))));
    }

    [Fact]
    public void DeserializerRejectsUnknownAndDuplicatePropertiesAtEveryLevel()
    {
        const string unknown = "{\"format\":\"thesingularityworkshop.forge-field-value\",\"schemaVersion\":1,\"value\":{\"kind\":\"string\",\"stringValue\":\"x\",\"extra\":true}}";
        const string duplicate = "{\"format\":\"thesingularityworkshop.forge-field-value\",\"schemaVersion\":1,\"value\":{\"kind\":\"object\",\"children\":{\"A\":{\"kind\":\"string\",\"stringValue\":\"x\",\"stringValue\":\"y\"}}}}";

        Assert.Throws<JsonException>(() => ForgeFieldValueSerializer.Deserialize(Encoding.UTF8.GetBytes(unknown)));
        Assert.Throws<JsonException>(() => ForgeFieldValueSerializer.Deserialize(Encoding.UTF8.GetBytes(duplicate)));
    }

    [Fact]
    public void DeserializerRejectsMalformedKindPayloadsAndOutOfRangeIntegers()
    {
        const string wrongPayload = "{\"format\":\"thesingularityworkshop.forge-field-value\",\"schemaVersion\":1,\"value\":{\"kind\":\"integer\",\"stringValue\":\"12\"}}";
        const string tooLarge = "{\"format\":\"thesingularityworkshop.forge-field-value\",\"schemaVersion\":1,\"value\":{\"kind\":\"integer\",\"integerValue\":9223372036854775808}}";
        const string unknownKind = "{\"format\":\"thesingularityworkshop.forge-field-value\",\"schemaVersion\":1,\"value\":{\"kind\":\"decimal\",\"value\":1}}";

        Assert.Throws<JsonException>(() => ForgeFieldValueSerializer.Deserialize(Encoding.UTF8.GetBytes(wrongPayload)));
        Assert.Throws<JsonException>(() => ForgeFieldValueSerializer.Deserialize(Encoding.UTF8.GetBytes(tooLarge)));
        Assert.Throws<NotSupportedException>(() => ForgeFieldValueSerializer.Deserialize(Encoding.UTF8.GetBytes(unknownKind)));
    }

    [Fact]
    public void DeserializerRejectsBlankNestedObjectFieldNames()
    {
        const string blankName = "{\\"format\\":\\"thesingularityworkshop.forge-field-value\\",\\"schemaVersion\\":1,\\"value\\":{\\"kind\\":\\"object\\",\\"children\\":{\\" \\":{\\"kind\\":\\"string\\",\\"stringValue\\":\\"x\\"}}}}";

        Assert.Throws<JsonException>(() =>
            ForgeFieldValueSerializer.Deserialize(Encoding.UTF8.GetBytes(blankName)));
    }

    [Fact]
    public void SerializerRejectsNonFiniteFloatValues()
    {
        Assert.Throws<JsonException>(() =>
            ForgeFieldValueSerializer.Serialize(ForgeFieldValue.FromFloat(double.NaN)));
        Assert.Throws<JsonException>(() => ForgeFieldValueSerializer.Deserialize(Encoding.UTF8.GetBytes(
            "{\"format\":\"thesingularityworkshop.forge-field-value\",\"schemaVersion\":1,\"value\":{\"kind\":\"float\",\"floatValue\":1e999}}")));
    }

    [Fact]
    public void SerializerRejectsUnpairedUtf16SurrogatesInsteadOfReplacingData()
    {
        Assert.Throws<JsonException>(() =>
            ForgeFieldValueSerializer.Serialize(ForgeFieldValue.FromString("\uD800")));
    }

    [Fact]
    public void DeserializerRejectsEmptyOrNonObjectDocuments()
    {
        Assert.Throws<ArgumentException>(() => ForgeFieldValueSerializer.Deserialize(ReadOnlyMemory<byte>.Empty));
        Assert.Throws<JsonException>(() => ForgeFieldValueSerializer.Deserialize(Encoding.UTF8.GetBytes("[]")));
    }
}
