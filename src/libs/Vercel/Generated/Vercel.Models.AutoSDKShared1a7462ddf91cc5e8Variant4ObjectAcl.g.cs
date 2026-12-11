
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl
    {
        /// <summary>
        ///
        /// </summary>
        AuthenticatedRead,
        /// <summary>
        ///
        /// </summary>
        AwsExecRead,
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
        /// <summary>
        ///
        /// </summary>
        PublicRead,
        /// <summary>
        ///
        /// </summary>
        PublicReadWrite,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAclExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl value)
        {
            return value switch
            {
                AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl.AuthenticatedRead => "authenticated-read",
                AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl.AwsExecRead => "aws-exec-read",
                AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl.BucketOwnerFullControl => "bucket-owner-full-control",
                AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl.BucketOwnerRead => "bucket-owner-read",
                AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl.Private => "private",
                AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl.PublicRead => "public-read",
                AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl.PublicReadWrite => "public-read-write",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl? ToEnum(string value)
        {
            return value switch
            {
                "authenticated-read" => AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl.AuthenticatedRead,
                "aws-exec-read" => AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl.AwsExecRead,
                "bucket-owner-full-control" => AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl.BucketOwnerFullControl,
                "bucket-owner-read" => AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl.BucketOwnerRead,
                "private" => AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl.Private,
                "public-read" => AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl.PublicRead,
                "public-read-write" => AutoSDKShared1a7462ddf91cc5e8Variant4ObjectAcl.PublicReadWrite,
                _ => null,
            };
        }
    }
}