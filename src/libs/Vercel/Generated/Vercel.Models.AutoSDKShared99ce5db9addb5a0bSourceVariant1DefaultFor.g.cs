
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Informational marker for a system-owned default drain.
    /// </summary>
    public enum AutoSDKShared99ce5db9addb5a0bSourceVariant1DefaultFor
    {
        /// <summary>
        ///
        /// </summary>
        EveTracing,
        /// <summary>
        ///
        /// </summary>
        NextjsTracing,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared99ce5db9addb5a0bSourceVariant1DefaultForExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared99ce5db9addb5a0bSourceVariant1DefaultFor value)
        {
            return value switch
            {
                AutoSDKShared99ce5db9addb5a0bSourceVariant1DefaultFor.EveTracing => "eve-tracing",
                AutoSDKShared99ce5db9addb5a0bSourceVariant1DefaultFor.NextjsTracing => "nextjs-tracing",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared99ce5db9addb5a0bSourceVariant1DefaultFor? ToEnum(string value)
        {
            return value switch
            {
                "eve-tracing" => AutoSDKShared99ce5db9addb5a0bSourceVariant1DefaultFor.EveTracing,
                "nextjs-tracing" => AutoSDKShared99ce5db9addb5a0bSourceVariant1DefaultFor.NextjsTracing,
                _ => null,
            };
        }
    }
}