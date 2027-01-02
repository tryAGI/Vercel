#nullable enable

namespace Vercel.JsonConverters
{
    /// <inheritdoc />
    public sealed class GetPageIntegrityConfigResponseScriptApprovalRulesRuleScopeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vercel.GetPageIntegrityConfigResponseScriptApprovalRulesRuleScope?>
    {
        /// <inheritdoc />
        public override global::Vercel.GetPageIntegrityConfigResponseScriptApprovalRulesRuleScope? Read(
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
                        return global::Vercel.GetPageIntegrityConfigResponseScriptApprovalRulesRuleScopeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Vercel.GetPageIntegrityConfigResponseScriptApprovalRulesRuleScope)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Vercel.GetPageIntegrityConfigResponseScriptApprovalRulesRuleScope?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vercel.GetPageIntegrityConfigResponseScriptApprovalRulesRuleScope? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Vercel.GetPageIntegrityConfigResponseScriptApprovalRulesRuleScopeExtensions.ToValueString(value.Value));
            }
        }
    }
}
