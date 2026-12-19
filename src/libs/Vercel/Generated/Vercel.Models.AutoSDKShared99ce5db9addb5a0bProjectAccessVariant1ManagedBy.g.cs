
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared99ce5db9addb5a0bProjectAccessVariant1ManagedBy
    {
        /// <summary>
        ///
        /// </summary>
        Drain,
        /// <summary>
        ///
        /// </summary>
        Integration,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared99ce5db9addb5a0bProjectAccessVariant1ManagedByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared99ce5db9addb5a0bProjectAccessVariant1ManagedBy value)
        {
            return value switch
            {
                AutoSDKShared99ce5db9addb5a0bProjectAccessVariant1ManagedBy.Drain => "drain",
                AutoSDKShared99ce5db9addb5a0bProjectAccessVariant1ManagedBy.Integration => "integration",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared99ce5db9addb5a0bProjectAccessVariant1ManagedBy? ToEnum(string value)
        {
            return value switch
            {
                "drain" => AutoSDKShared99ce5db9addb5a0bProjectAccessVariant1ManagedBy.Drain,
                "integration" => AutoSDKShared99ce5db9addb5a0bProjectAccessVariant1ManagedBy.Integration,
                _ => null,
            };
        }
    }
}