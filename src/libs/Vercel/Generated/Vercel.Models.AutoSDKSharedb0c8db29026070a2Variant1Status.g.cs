
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedb0c8db29026070a2Variant1Status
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
    public static class AutoSDKSharedb0c8db29026070a2Variant1StatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedb0c8db29026070a2Variant1Status value)
        {
            return value switch
            {
                AutoSDKSharedb0c8db29026070a2Variant1Status.Approved => "approved",
                AutoSDKSharedb0c8db29026070a2Variant1Status.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedb0c8db29026070a2Variant1Status? ToEnum(string value)
        {
            return value switch
            {
                "approved" => AutoSDKSharedb0c8db29026070a2Variant1Status.Approved,
                "rejected" => AutoSDKSharedb0c8db29026070a2Variant1Status.Rejected,
                _ => null,
            };
        }
    }
}