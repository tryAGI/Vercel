
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedec84696fdd3a631cNodeVersion
    {
        /// <summary>
        ///
        /// </summary>
        x10X,
        /// <summary>
        ///
        /// </summary>
        x12X,
        /// <summary>
        ///
        /// </summary>
        x14X,
        /// <summary>
        ///
        /// </summary>
        x16X,
        /// <summary>
        ///
        /// </summary>
        x18X,
        /// <summary>
        ///
        /// </summary>
        x20X,
        /// <summary>
        ///
        /// </summary>
        x22X,
        /// <summary>
        ///
        /// </summary>
        x24X,
        /// <summary>
        ///
        /// </summary>
        x26X,
        /// <summary>
        ///
        /// </summary>
        x810X,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedec84696fdd3a631cNodeVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedec84696fdd3a631cNodeVersion value)
        {
            return value switch
            {
                AutoSDKSharedec84696fdd3a631cNodeVersion.x10X => "10.x",
                AutoSDKSharedec84696fdd3a631cNodeVersion.x12X => "12.x",
                AutoSDKSharedec84696fdd3a631cNodeVersion.x14X => "14.x",
                AutoSDKSharedec84696fdd3a631cNodeVersion.x16X => "16.x",
                AutoSDKSharedec84696fdd3a631cNodeVersion.x18X => "18.x",
                AutoSDKSharedec84696fdd3a631cNodeVersion.x20X => "20.x",
                AutoSDKSharedec84696fdd3a631cNodeVersion.x22X => "22.x",
                AutoSDKSharedec84696fdd3a631cNodeVersion.x24X => "24.x",
                AutoSDKSharedec84696fdd3a631cNodeVersion.x26X => "26.x",
                AutoSDKSharedec84696fdd3a631cNodeVersion.x810X => "8.10.x",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedec84696fdd3a631cNodeVersion? ToEnum(string value)
        {
            return value switch
            {
                "10.x" => AutoSDKSharedec84696fdd3a631cNodeVersion.x10X,
                "12.x" => AutoSDKSharedec84696fdd3a631cNodeVersion.x12X,
                "14.x" => AutoSDKSharedec84696fdd3a631cNodeVersion.x14X,
                "16.x" => AutoSDKSharedec84696fdd3a631cNodeVersion.x16X,
                "18.x" => AutoSDKSharedec84696fdd3a631cNodeVersion.x18X,
                "20.x" => AutoSDKSharedec84696fdd3a631cNodeVersion.x20X,
                "22.x" => AutoSDKSharedec84696fdd3a631cNodeVersion.x22X,
                "24.x" => AutoSDKSharedec84696fdd3a631cNodeVersion.x24X,
                "26.x" => AutoSDKSharedec84696fdd3a631cNodeVersion.x26X,
                "8.10.x" => AutoSDKSharedec84696fdd3a631cNodeVersion.x810X,
                _ => null,
            };
        }
    }
}