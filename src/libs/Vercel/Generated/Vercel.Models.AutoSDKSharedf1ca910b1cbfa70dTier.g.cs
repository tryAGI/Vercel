
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf1ca910b1cbfa70dTier
    {
        /// <summary>
        ///
        /// </summary>
        Critical,
        /// <summary>
        ///
        /// </summary>
        Priority,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf1ca910b1cbfa70dTierExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf1ca910b1cbfa70dTier value)
        {
            return value switch
            {
                AutoSDKSharedf1ca910b1cbfa70dTier.Critical => "critical",
                AutoSDKSharedf1ca910b1cbfa70dTier.Priority => "priority",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf1ca910b1cbfa70dTier? ToEnum(string value)
        {
            return value switch
            {
                "critical" => AutoSDKSharedf1ca910b1cbfa70dTier.Critical,
                "priority" => AutoSDKSharedf1ca910b1cbfa70dTier.Priority,
                _ => null,
            };
        }
    }
}