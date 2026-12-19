
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9LastAliasRequestType
    {
        /// <summary>
        ///
        /// </summary>
        Promote,
        /// <summary>
        ///
        /// </summary>
        Rollback,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf4ec371acca0a7c9LastAliasRequestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9LastAliasRequestType value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9LastAliasRequestType.Promote => "promote",
                AutoSDKSharedf4ec371acca0a7c9LastAliasRequestType.Rollback => "rollback",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9LastAliasRequestType? ToEnum(string value)
        {
            return value switch
            {
                "promote" => AutoSDKSharedf4ec371acca0a7c9LastAliasRequestType.Promote,
                "rollback" => AutoSDKSharedf4ec371acca0a7c9LastAliasRequestType.Rollback,
                _ => null,
            };
        }
    }
}