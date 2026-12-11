
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1be57e82fc20ba42ProjectAccessVariant2ManagedBy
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
    public static class AutoSDKShared1be57e82fc20ba42ProjectAccessVariant2ManagedByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1be57e82fc20ba42ProjectAccessVariant2ManagedBy value)
        {
            return value switch
            {
                AutoSDKShared1be57e82fc20ba42ProjectAccessVariant2ManagedBy.Drain => "drain",
                AutoSDKShared1be57e82fc20ba42ProjectAccessVariant2ManagedBy.Integration => "integration",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1be57e82fc20ba42ProjectAccessVariant2ManagedBy? ToEnum(string value)
        {
            return value switch
            {
                "drain" => AutoSDKShared1be57e82fc20ba42ProjectAccessVariant2ManagedBy.Drain,
                "integration" => AutoSDKShared1be57e82fc20ba42ProjectAccessVariant2ManagedBy.Integration,
                _ => null,
            };
        }
    }
}