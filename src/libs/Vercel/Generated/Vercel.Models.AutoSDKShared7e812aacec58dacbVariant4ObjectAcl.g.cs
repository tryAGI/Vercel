
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7e812aacec58dacbVariant4ObjectAcl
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
    public static class AutoSDKShared7e812aacec58dacbVariant4ObjectAclExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7e812aacec58dacbVariant4ObjectAcl value)
        {
            return value switch
            {
                AutoSDKShared7e812aacec58dacbVariant4ObjectAcl.AuthenticatedRead => "authenticated-read",
                AutoSDKShared7e812aacec58dacbVariant4ObjectAcl.AwsExecRead => "aws-exec-read",
                AutoSDKShared7e812aacec58dacbVariant4ObjectAcl.BucketOwnerFullControl => "bucket-owner-full-control",
                AutoSDKShared7e812aacec58dacbVariant4ObjectAcl.BucketOwnerRead => "bucket-owner-read",
                AutoSDKShared7e812aacec58dacbVariant4ObjectAcl.Private => "private",
                AutoSDKShared7e812aacec58dacbVariant4ObjectAcl.PublicRead => "public-read",
                AutoSDKShared7e812aacec58dacbVariant4ObjectAcl.PublicReadWrite => "public-read-write",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7e812aacec58dacbVariant4ObjectAcl? ToEnum(string value)
        {
            return value switch
            {
                "authenticated-read" => AutoSDKShared7e812aacec58dacbVariant4ObjectAcl.AuthenticatedRead,
                "aws-exec-read" => AutoSDKShared7e812aacec58dacbVariant4ObjectAcl.AwsExecRead,
                "bucket-owner-full-control" => AutoSDKShared7e812aacec58dacbVariant4ObjectAcl.BucketOwnerFullControl,
                "bucket-owner-read" => AutoSDKShared7e812aacec58dacbVariant4ObjectAcl.BucketOwnerRead,
                "private" => AutoSDKShared7e812aacec58dacbVariant4ObjectAcl.Private,
                "public-read" => AutoSDKShared7e812aacec58dacbVariant4ObjectAcl.PublicRead,
                "public-read-write" => AutoSDKShared7e812aacec58dacbVariant4ObjectAcl.PublicReadWrite,
                _ => null,
            };
        }
    }
}