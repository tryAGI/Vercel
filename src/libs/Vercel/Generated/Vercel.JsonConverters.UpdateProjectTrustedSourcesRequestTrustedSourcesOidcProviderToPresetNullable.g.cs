#nullable enable

namespace Vercel.JsonConverters
{
    /// <inheritdoc />
    public sealed class UpdateProjectTrustedSourcesRequestTrustedSourcesOidcProviderToPresetNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vercel.UpdateProjectTrustedSourcesRequestTrustedSourcesOidcProviderToPreset?>
    {
        /// <inheritdoc />
        public override global::Vercel.UpdateProjectTrustedSourcesRequestTrustedSourcesOidcProviderToPreset? Read(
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
                        return global::Vercel.UpdateProjectTrustedSourcesRequestTrustedSourcesOidcProviderToPresetExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Vercel.UpdateProjectTrustedSourcesRequestTrustedSourcesOidcProviderToPreset)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Vercel.UpdateProjectTrustedSourcesRequestTrustedSourcesOidcProviderToPreset?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vercel.UpdateProjectTrustedSourcesRequestTrustedSourcesOidcProviderToPreset? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Vercel.UpdateProjectTrustedSourcesRequestTrustedSourcesOidcProviderToPresetExtensions.ToValueString(value.Value));
            }
        }
    }
}
