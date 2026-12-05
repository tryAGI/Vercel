
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf1ca910b1cbfa70dNodeVersion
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
    public static class AutoSDKSharedf1ca910b1cbfa70dNodeVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf1ca910b1cbfa70dNodeVersion value)
        {
            return value switch
            {
                AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x10X => "10.x",
                AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x12X => "12.x",
                AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x14X => "14.x",
                AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x16X => "16.x",
                AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x18X => "18.x",
                AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x20X => "20.x",
                AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x22X => "22.x",
                AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x24X => "24.x",
                AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x26X => "26.x",
                AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x810X => "8.10.x",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf1ca910b1cbfa70dNodeVersion? ToEnum(string value)
        {
            return value switch
            {
                "10.x" => AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x10X,
                "12.x" => AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x12X,
                "14.x" => AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x14X,
                "16.x" => AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x16X,
                "18.x" => AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x18X,
                "20.x" => AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x20X,
                "22.x" => AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x22X,
                "24.x" => AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x24X,
                "26.x" => AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x26X,
                "8.10.x" => AutoSDKSharedf1ca910b1cbfa70dNodeVersion.x810X,
                _ => null,
            };
        }
    }
}