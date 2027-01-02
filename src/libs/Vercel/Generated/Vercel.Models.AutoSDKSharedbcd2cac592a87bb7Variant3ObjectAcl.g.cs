
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedbcd2cac592a87bb7Variant3ObjectAcl
    {
        /// <summary>
        ///
        /// </summary>
        BucketOwnerFullControl,
        /// <summary>
        ///
        /// </summary>
        BucketOwnerRead,
        /// <summary>
        ///
        /// </summary>
        Private,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedbcd2cac592a87bb7Variant3ObjectAclExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedbcd2cac592a87bb7Variant3ObjectAcl value)
        {
            return value switch
            {
                AutoSDKSharedbcd2cac592a87bb7Variant3ObjectAcl.BucketOwnerFullControl => "bucket-owner-full-control",
                AutoSDKSharedbcd2cac592a87bb7Variant3ObjectAcl.BucketOwnerRead => "bucket-owner-read",
                AutoSDKSharedbcd2cac592a87bb7Variant3ObjectAcl.Private => "private",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedbcd2cac592a87bb7Variant3ObjectAcl? ToEnum(string value)
        {
            return value switch
            {
                "bucket-owner-full-control" => AutoSDKSharedbcd2cac592a87bb7Variant3ObjectAcl.BucketOwnerFullControl,
                "bucket-owner-read" => AutoSDKSharedbcd2cac592a87bb7Variant3ObjectAcl.BucketOwnerRead,
                "private" => AutoSDKSharedbcd2cac592a87bb7Variant3ObjectAcl.Private,
                _ => null,
            };
        }
    }
}