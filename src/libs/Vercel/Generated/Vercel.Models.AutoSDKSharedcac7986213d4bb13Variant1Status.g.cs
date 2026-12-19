
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedcac7986213d4bb13Variant1Status
    {
        /// <summary>
        ///
        /// </summary>
        Approved,
        /// <summary>
        ///
        /// </summary>
        Rejected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedcac7986213d4bb13Variant1StatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedcac7986213d4bb13Variant1Status value)
        {
            return value switch
            {
                AutoSDKSharedcac7986213d4bb13Variant1Status.Approved => "approved",
                AutoSDKSharedcac7986213d4bb13Variant1Status.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedcac7986213d4bb13Variant1Status? ToEnum(string value)
        {
            return value switch
            {
                "approved" => AutoSDKSharedcac7986213d4bb13Variant1Status.Approved,
                "rejected" => AutoSDKSharedcac7986213d4bb13Variant1Status.Rejected,
                _ => null,
            };
        }
    }
}