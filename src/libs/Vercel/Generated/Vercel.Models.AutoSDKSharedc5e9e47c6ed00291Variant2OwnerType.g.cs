
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc5e9e47c6ed00291Variant2OwnerType
    {
        /// <summary>
        ///
        /// </summary>
        Team,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedc5e9e47c6ed00291Variant2OwnerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc5e9e47c6ed00291Variant2OwnerType value)
        {
            return value switch
            {
                AutoSDKSharedc5e9e47c6ed00291Variant2OwnerType.Team => "team",
                AutoSDKSharedc5e9e47c6ed00291Variant2OwnerType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc5e9e47c6ed00291Variant2OwnerType? ToEnum(string value)
        {
            return value switch
            {
                "team" => AutoSDKSharedc5e9e47c6ed00291Variant2OwnerType.Team,
                "user" => AutoSDKSharedc5e9e47c6ed00291Variant2OwnerType.User,
                _ => null,
            };
        }
    }
}