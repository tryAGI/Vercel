
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedb0c8db29026070a2Variant4ErrorCode
    {
        /// <summary>
        ///
        /// </summary>
        Conflict,
        /// <summary>
        ///
        /// </summary>
        InternalServerError,
        /// <summary>
        ///
        /// </summary>
        InvalidState,
        /// <summary>
        ///
        /// </summary>
        NotFound,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedb0c8db29026070a2Variant4ErrorCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedb0c8db29026070a2Variant4ErrorCode value)
        {
            return value switch
            {
                AutoSDKSharedb0c8db29026070a2Variant4ErrorCode.Conflict => "conflict",
                AutoSDKSharedb0c8db29026070a2Variant4ErrorCode.InternalServerError => "internal_server_error",
                AutoSDKSharedb0c8db29026070a2Variant4ErrorCode.InvalidState => "invalid_state",
                AutoSDKSharedb0c8db29026070a2Variant4ErrorCode.NotFound => "not_found",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedb0c8db29026070a2Variant4ErrorCode? ToEnum(string value)
        {
            return value switch
            {
                "conflict" => AutoSDKSharedb0c8db29026070a2Variant4ErrorCode.Conflict,
                "internal_server_error" => AutoSDKSharedb0c8db29026070a2Variant4ErrorCode.InternalServerError,
                "invalid_state" => AutoSDKSharedb0c8db29026070a2Variant4ErrorCode.InvalidState,
                "not_found" => AutoSDKSharedb0c8db29026070a2Variant4ErrorCode.NotFound,
                _ => null,
            };
        }
    }
}