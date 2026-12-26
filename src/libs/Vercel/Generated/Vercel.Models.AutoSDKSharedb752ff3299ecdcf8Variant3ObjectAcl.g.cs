
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedb752ff3299ecdcf8Variant3ObjectAcl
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
    public static class AutoSDKSharedb752ff3299ecdcf8Variant3ObjectAclExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedb752ff3299ecdcf8Variant3ObjectAcl value)
        {
            return value switch
            {
                AutoSDKSharedb752ff3299ecdcf8Variant3ObjectAcl.BucketOwnerFullControl => "bucket-owner-full-control",
                AutoSDKSharedb752ff3299ecdcf8Variant3ObjectAcl.BucketOwnerRead => "bucket-owner-read",
                AutoSDKSharedb752ff3299ecdcf8Variant3ObjectAcl.Private => "private",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedb752ff3299ecdcf8Variant3ObjectAcl? ToEnum(string value)
        {
            return value switch
            {
                "bucket-owner-full-control" => AutoSDKSharedb752ff3299ecdcf8Variant3ObjectAcl.BucketOwnerFullControl,
                "bucket-owner-read" => AutoSDKSharedb752ff3299ecdcf8Variant3ObjectAcl.BucketOwnerRead,
                "private" => AutoSDKSharedb752ff3299ecdcf8Variant3ObjectAcl.Private,
                _ => null,
            };
        }
    }
}