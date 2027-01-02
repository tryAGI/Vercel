#nullable enable

namespace Vercel.JsonConverters
{
    /// <inheritdoc />
    public sealed class GetStorageStoresByIdResponseStoreBillingStateJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vercel.GetStorageStoresByIdResponseStoreBillingState>
    {
        /// <inheritdoc />
        public override global::Vercel.GetStorageStoresByIdResponseStoreBillingState Read(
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
                        return global::Vercel.GetStorageStoresByIdResponseStoreBillingStateExtensions.ToEnum(stringValue) ?? default;
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Vercel.GetStorageStoresByIdResponseStoreBillingState)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Vercel.GetStorageStoresByIdResponseStoreBillingState);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vercel.GetStorageStoresByIdResponseStoreBillingState value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            writer.WriteStringValue(global::Vercel.GetStorageStoresByIdResponseStoreBillingStateExtensions.ToValueString(value));
        }
    }
}
