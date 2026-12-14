using System.Buffers;
using System.Text;
using System.Text.Json;

namespace TheSingularityWorkshop.Forge;

/// <summary>
/// Serializes the Forge's immutable typed editor values as a standalone, versioned
/// editor document. This is not a MicroBundle configuration payload and does not
/// establish stable parameter identities or a runtime wire contract.
/// </summary>
public static class ForgeFieldValueSerializer
{
    public const string FormatId = "thesingularityworkshop.forge-field-value";
    public const int CurrentSchemaVersion = 1;

    public static byte[] Serialize(ForgeFieldValue value)
    {
        ArgumentNullException.ThrowIfNull(value);

        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            writer.WriteString("format", FormatId);
            writer.WriteNumber("schemaVersion", CurrentSchemaVersion);
            writer.WritePropertyName("value");
            WriteValue(writer, value);
            writer.WriteEndObject();
        }

        return stream.ToArray();
    }

    public static ForgeFieldValue Deserialize(ReadOnlyMemory<byte> utf8Json)
    {
        if (utf8Json.IsEmpty)
            throw new ArgumentException("Field-value document cannot be empty.", nameof(utf8Json));

        using var document = JsonDocument.Parse(utf8Json);
        RejectDuplicateProperties(document.RootElement);

        var root = document.RootElement;
        RequireObject(root, "The field-value document must be a JSON object.");
        RequireExactProperties(root, "format", "schemaVersion", "value");

        var format = root.GetProperty("format");
        if (format.ValueKind != JsonValueKind.String ||
            !string.Equals(format.GetString(), FormatId, StringComparison.Ordinal))
            throw new NotSupportedException("The field-value document format is not supported.");

        var version = root.GetProperty("schemaVersion");
        if (!version.TryGetInt32(out var schemaVersion) || schemaVersion != CurrentSchemaVersion)
            throw new NotSupportedException("The field-value document schema version is not supported.");

        return ReadValue(root.GetProperty("value"));
    }

    private static void WriteValue(Utf8JsonWriter writer, ForgeFieldValue value)
    {
        writer.WriteStartObject();
        writer.WriteString("kind", value.Kind switch
        {
            ForgeFieldValueKind.String => "string",
            ForgeFieldValueKind.Integer => "integer",
            ForgeFieldValueKind.Float => "float",
            ForgeFieldValueKind.Boolean => "boolean",
            ForgeFieldValueKind.Object => "object",
            _ => throw new JsonException($"Unsupported Forge field value kind '{value.Kind}'.")
        });

        switch (value.Kind)
        {
            case ForgeFieldValueKind.String:
                var text = value.StringValue!;
                if (!IsWellFormedUtf16(text))
                    throw new JsonException("String values must contain well-formed UTF-16.");
                writer.WriteString("stringValue", text);
                break;
            case ForgeFieldValueKind.Integer:
                writer.WriteNumber("integerValue", value.IntegerValue!.Value);
                break;
            case ForgeFieldValueKind.Float:
                if (!double.IsFinite(value.FloatValue!.Value))
                    throw new JsonException("Float values must be finite.");
                writer.WriteNumber("floatValue", value.FloatValue.Value);
                break;
            case ForgeFieldValueKind.Boolean:
                writer.WriteBoolean("booleanValue", value.BooleanValue!.Value);
                break;
            case ForgeFieldValueKind.Object:
                writer.WritePropertyName("children");
                writer.WriteStartObject();
                foreach (var child in value.Children)
                {
                    writer.WritePropertyName(child.Key);
                    WriteValue(writer, child.Value);
                }
                writer.WriteEndObject();
                break;
            default:
                throw new JsonException($"Unsupported Forge field value kind '{value.Kind}'.");
        }

        writer.WriteEndObject();
    }

    private static ForgeFieldValue ReadValue(JsonElement element)
    {
        RequireObject(element, "A field value must be a JSON object.");
        var kindElement = RequiredProperty(element, "kind");
        if (kindElement.ValueKind != JsonValueKind.String)
            throw new JsonException("A field value kind must be a string.");

        var kind = kindElement.GetString();
        switch (kind)
        {
            case "string":
                RequireExactProperties(element, "kind", "stringValue");
                var stringValue = RequiredProperty(element, "stringValue");
                if (stringValue.ValueKind != JsonValueKind.String)
                    throw new JsonException("A string field value must contain a stringValue.");
                return ForgeFieldValue.FromString(stringValue.GetString()!);

            case "integer":
                RequireExactProperties(element, "kind", "integerValue");
                var integerValue = RequiredProperty(element, "integerValue");
                if (!integerValue.TryGetInt64(out var integer))
                    throw new JsonException("An integer field value must contain an Int64 integerValue.");
                return ForgeFieldValue.FromInteger(integer);

            case "float":
                RequireExactProperties(element, "kind", "floatValue");
                var floatValue = RequiredProperty(element, "floatValue");
                if (!floatValue.TryGetDouble(out var number) || !double.IsFinite(number))
                    throw new JsonException("A float field value must contain a finite floatValue.");
                return ForgeFieldValue.FromFloat(number);

            case "boolean":
                RequireExactProperties(element, "kind", "booleanValue");
                var booleanValue = RequiredProperty(element, "booleanValue");
                if (booleanValue.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                    throw new JsonException("A boolean field value must contain a booleanValue.");
                return ForgeFieldValue.FromBoolean(booleanValue.GetBoolean());

            case "object":
                RequireExactProperties(element, "kind", "children");
                var children = RequiredProperty(element, "children");
                RequireObject(children, "Object field-value children must be a JSON object.");
                try
                {
                    return ForgeFieldValue.FromObject(children.EnumerateObject().Select(
                        property => new KeyValuePair<string, ForgeFieldValue>(
                            property.Name, ReadValue(property.Value))));
                }
                catch (ArgumentException exception)
                {
                    throw new JsonException("Object field-value names must be non-empty and unique.", exception);
                }

            default:
                throw new NotSupportedException($"Field value kind '{kind}' is not supported.");
        }
    }

    private static bool IsWellFormedUtf16(string value)
    {
        var remaining = value.AsSpan();
        while (!remaining.IsEmpty)
        {
            if (Rune.DecodeFromUtf16(remaining, out _, out var consumed) != OperationStatus.Done)
                return false;
            remaining = remaining[consumed..];
        }

        return true;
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
            throw new JsonException("The field-value document contains missing or unknown properties.");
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
