#nullable enable

namespace Vercel.JsonConverters
{
    /// <inheritdoc />
    public sealed class DeletePageIntegrityResourceRequestEnumType3NullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vercel.DeletePageIntegrityResourceRequestEnumType3?>
    {
        /// <inheritdoc />
        public override global::Vercel.DeletePageIntegrityResourceRequestEnumType3? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Vercel.DeletePageIntegrityResourceRequestEnumType3Extensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Vercel.DeletePageIntegrityResourceRequestEnumType3)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Vercel.DeletePageIntegrityResourceRequestEnumType3?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vercel.DeletePageIntegrityResourceRequestEnumType3? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Vercel.DeletePageIntegrityResourceRequestEnumType3Extensions.ToValueString(value.Value));
            }
        }
    }
}
