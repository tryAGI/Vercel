
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShareddee6bee196956e41ProjectAccessVariant1ManagedBy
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
    public static class AutoSDKShareddee6bee196956e41ProjectAccessVariant1ManagedByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShareddee6bee196956e41ProjectAccessVariant1ManagedBy value)
        {
            return value switch
            {
                AutoSDKShareddee6bee196956e41ProjectAccessVariant1ManagedBy.Drain => "drain",
                AutoSDKShareddee6bee196956e41ProjectAccessVariant1ManagedBy.Integration => "integration",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShareddee6bee196956e41ProjectAccessVariant1ManagedBy? ToEnum(string value)
        {
            return value switch
            {
                "drain" => AutoSDKShareddee6bee196956e41ProjectAccessVariant1ManagedBy.Drain,
                "integration" => AutoSDKShareddee6bee196956e41ProjectAccessVariant1ManagedBy.Integration,
                _ => null,
            };
        }
    }
}