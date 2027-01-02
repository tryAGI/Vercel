
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BatchDeletePageIntegrityItemsResponseResultErrorCode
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
    public static class BatchDeletePageIntegrityItemsResponseResultErrorCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchDeletePageIntegrityItemsResponseResultErrorCode value)
        {
            return value switch
            {
                BatchDeletePageIntegrityItemsResponseResultErrorCode.Conflict => "conflict",
                BatchDeletePageIntegrityItemsResponseResultErrorCode.InternalServerError => "internal_server_error",
                BatchDeletePageIntegrityItemsResponseResultErrorCode.InvalidState => "invalid_state",
                BatchDeletePageIntegrityItemsResponseResultErrorCode.NotFound => "not_found",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchDeletePageIntegrityItemsResponseResultErrorCode? ToEnum(string value)
        {
            return value switch
            {
                "conflict" => BatchDeletePageIntegrityItemsResponseResultErrorCode.Conflict,
                "internal_server_error" => BatchDeletePageIntegrityItemsResponseResultErrorCode.InternalServerError,
                "invalid_state" => BatchDeletePageIntegrityItemsResponseResultErrorCode.InvalidState,
                "not_found" => BatchDeletePageIntegrityItemsResponseResultErrorCode.NotFound,
                _ => null,
            };
        }
    }
}