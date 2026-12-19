#nullable enable

namespace Vercel.JsonConverters
{
    /// <inheritdoc />
    public sealed class ApprovePageIntegrityItemRequestVariant3AllowlistScopeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vercel.ApprovePageIntegrityItemRequestVariant3AllowlistScope?>
    {
        /// <inheritdoc />
        public override global::Vercel.ApprovePageIntegrityItemRequestVariant3AllowlistScope? Read(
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
                        return global::Vercel.ApprovePageIntegrityItemRequestVariant3AllowlistScopeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Vercel.ApprovePageIntegrityItemRequestVariant3AllowlistScope)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Vercel.ApprovePageIntegrityItemRequestVariant3AllowlistScope?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vercel.ApprovePageIntegrityItemRequestVariant3AllowlistScope? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Vercel.ApprovePageIntegrityItemRequestVariant3AllowlistScopeExtensions.ToValueString(value.Value));
            }
        }
    }
}
