
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1a7462ddf91cc5e8Variant4ServerSideEncryption
    {
        /// <summary>
        ///
        /// </summary>
        Aes256,
        /// <summary>
        ///
        /// </summary>
        Aws_kms,
        /// <summary>
        ///
        /// </summary>
        Aws_kms_dsse,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared1a7462ddf91cc5e8Variant4ServerSideEncryptionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1a7462ddf91cc5e8Variant4ServerSideEncryption value)
        {
            return value switch
            {
                AutoSDKShared1a7462ddf91cc5e8Variant4ServerSideEncryption.Aes256 => "AES256",
                AutoSDKShared1a7462ddf91cc5e8Variant4ServerSideEncryption.Aws_kms => "aws:kms",
                AutoSDKShared1a7462ddf91cc5e8Variant4ServerSideEncryption.Aws_kms_dsse => "aws:kms:dsse",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1a7462ddf91cc5e8Variant4ServerSideEncryption? ToEnum(string value)
        {
            return value switch
            {
                "AES256" => AutoSDKShared1a7462ddf91cc5e8Variant4ServerSideEncryption.Aes256,
                "aws:kms" => AutoSDKShared1a7462ddf91cc5e8Variant4ServerSideEncryption.Aws_kms,
                "aws:kms:dsse" => AutoSDKShared1a7462ddf91cc5e8Variant4ServerSideEncryption.Aws_kms_dsse,
                _ => null,
            };
        }
    }
}