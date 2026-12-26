
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared6b0410b84d032651Status
    {
        /// <summary>
        ///
        /// </summary>
        Approved,
        /// <summary>
        ///
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Rejected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared6b0410b84d032651StatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6b0410b84d032651Status value)
        {
            return value switch
            {
                AutoSDKShared6b0410b84d032651Status.Approved => "approved",
                AutoSDKShared6b0410b84d032651Status.Pending => "pending",
                AutoSDKShared6b0410b84d032651Status.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6b0410b84d032651Status? ToEnum(string value)
        {
            return value switch
            {
                "approved" => AutoSDKShared6b0410b84d032651Status.Approved,
                "pending" => AutoSDKShared6b0410b84d032651Status.Pending,
                "rejected" => AutoSDKShared6b0410b84d032651Status.Rejected,
                _ => null,
            };
        }
    }
}