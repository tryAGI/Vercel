
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Which tracing destination this rule applies to. `internal` is the hidden Vercel production-tracing drain (internal delivery); `external` is any customer-configured drain. Derived from the owning drain's delivery type when project tracing is computed; absent on configs persisted before this field existed.
    /// </summary>
    public enum AutoSDKSharedd7f67a0f833193eaTracingSamplingRuleDestination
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
    public static class AutoSDKSharedd7f67a0f833193eaTracingSamplingRuleDestinationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7f67a0f833193eaTracingSamplingRuleDestination value)
        {
            return value switch
            {
                AutoSDKSharedd7f67a0f833193eaTracingSamplingRuleDestination.External => "external",
                AutoSDKSharedd7f67a0f833193eaTracingSamplingRuleDestination.Internal => "internal",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7f67a0f833193eaTracingSamplingRuleDestination? ToEnum(string value)
        {
            return value switch
            {
                "external" => AutoSDKSharedd7f67a0f833193eaTracingSamplingRuleDestination.External,
                "internal" => AutoSDKSharedd7f67a0f833193eaTracingSamplingRuleDestination.Internal,
                _ => null,
            };
        }
    }
}