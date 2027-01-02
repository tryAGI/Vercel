#nullable enable

namespace Vercel.JsonConverters
{
    /// <inheritdoc />
    public sealed class BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScopeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScope?>
    {
        /// <inheritdoc />
        public override global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScope? Read(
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
                        return global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScopeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScope)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScope?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScope? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Vercel.BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScopeExtensions.ToValueString(value.Value));
            }
        }
    }
}
