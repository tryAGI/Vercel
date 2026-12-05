
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Which tracing destination this rule applies to. `internal` is the hidden Vercel production-tracing drain (internal delivery); `external` is any customer-configured drain. Derived from the owning drain's delivery type when project tracing is computed; absent on configs persisted before this field existed.
    /// </summary>
    public enum AutoSDKSharedf1ca910b1cbfa70dTracingSamplingRuleDestination
    {
        /// <summary>
        ///
        /// </summary>
        External,
        /// <summary>
        ///
        /// </summary>
        Internal,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf1ca910b1cbfa70dTracingSamplingRuleDestinationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf1ca910b1cbfa70dTracingSamplingRuleDestination value)
        {
            return value switch
            {
                AutoSDKSharedf1ca910b1cbfa70dTracingSamplingRuleDestination.External => "external",
                AutoSDKSharedf1ca910b1cbfa70dTracingSamplingRuleDestination.Internal => "internal",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf1ca910b1cbfa70dTracingSamplingRuleDestination? ToEnum(string value)
        {
            return value switch
            {
                "external" => AutoSDKSharedf1ca910b1cbfa70dTracingSamplingRuleDestination.External,
                "internal" => AutoSDKSharedf1ca910b1cbfa70dTracingSamplingRuleDestination.Internal,
                _ => null,
            };
        }
    }
}