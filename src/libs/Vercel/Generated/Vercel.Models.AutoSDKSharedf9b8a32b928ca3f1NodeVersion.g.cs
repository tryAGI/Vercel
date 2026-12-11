
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf9b8a32b928ca3f1NodeVersion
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
    public static class AutoSDKSharedf9b8a32b928ca3f1NodeVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf9b8a32b928ca3f1NodeVersion value)
        {
            return value switch
            {
                AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x10X => "10.x",
                AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x12X => "12.x",
                AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x14X => "14.x",
                AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x16X => "16.x",
                AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x18X => "18.x",
                AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x20X => "20.x",
                AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x22X => "22.x",
                AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x24X => "24.x",
                AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x26X => "26.x",
                AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x810X => "8.10.x",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf9b8a32b928ca3f1NodeVersion? ToEnum(string value)
        {
            return value switch
            {
                "10.x" => AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x10X,
                "12.x" => AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x12X,
                "14.x" => AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x14X,
                "16.x" => AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x16X,
                "18.x" => AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x18X,
                "20.x" => AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x20X,
                "22.x" => AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x22X,
                "24.x" => AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x24X,
                "26.x" => AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x26X,
                "8.10.x" => AutoSDKSharedf9b8a32b928ca3f1NodeVersion.x810X,
                _ => null,
            };
        }
    }
}