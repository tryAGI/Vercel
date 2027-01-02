#nullable enable

namespace Vercel.JsonConverters
{
    /// <inheritdoc />
    public sealed class BatchDeletePageIntegrityItemsResponseResultErrorCodeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vercel.BatchDeletePageIntegrityItemsResponseResultErrorCode?>
    {
        /// <inheritdoc />
        public override global::Vercel.BatchDeletePageIntegrityItemsResponseResultErrorCode? Read(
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
                        return global::Vercel.BatchDeletePageIntegrityItemsResponseResultErrorCodeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Vercel.BatchDeletePageIntegrityItemsResponseResultErrorCode)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Vercel.BatchDeletePageIntegrityItemsResponseResultErrorCode?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vercel.BatchDeletePageIntegrityItemsResponseResultErrorCode? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Vercel.BatchDeletePageIntegrityItemsResponseResultErrorCodeExtensions.ToValueString(value.Value));
            }
        }
    }
}
