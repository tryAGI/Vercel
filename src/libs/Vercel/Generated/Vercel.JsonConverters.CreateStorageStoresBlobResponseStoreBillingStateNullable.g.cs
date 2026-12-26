#nullable enable

namespace Vercel.JsonConverters
{
    /// <inheritdoc />
    public sealed class CreateStorageStoresBlobResponseStoreBillingStateNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vercel.CreateStorageStoresBlobResponseStoreBillingState?>
    {
        /// <inheritdoc />
        public override global::Vercel.CreateStorageStoresBlobResponseStoreBillingState? Read(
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
                        return global::Vercel.CreateStorageStoresBlobResponseStoreBillingStateExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Vercel.CreateStorageStoresBlobResponseStoreBillingState)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Vercel.CreateStorageStoresBlobResponseStoreBillingState?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vercel.CreateStorageStoresBlobResponseStoreBillingState? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Vercel.CreateStorageStoresBlobResponseStoreBillingStateExtensions.ToValueString(value.Value));
            }
        }
    }
}
