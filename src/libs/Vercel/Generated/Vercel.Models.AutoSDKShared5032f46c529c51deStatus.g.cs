
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared5032f46c529c51deStatus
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
    public static class AutoSDKShared5032f46c529c51deStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5032f46c529c51deStatus value)
        {
            return value switch
            {
                AutoSDKShared5032f46c529c51deStatus.Approved => "approved",
                AutoSDKShared5032f46c529c51deStatus.Pending => "pending",
                AutoSDKShared5032f46c529c51deStatus.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5032f46c529c51deStatus? ToEnum(string value)
        {
            return value switch
            {
                "approved" => AutoSDKShared5032f46c529c51deStatus.Approved,
                "pending" => AutoSDKShared5032f46c529c51deStatus.Pending,
                "rejected" => AutoSDKShared5032f46c529c51deStatus.Rejected,
                _ => null,
            };
        }
    }
}