
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Default Value: AES256
    /// </summary>
    public enum AutoSDKSharedb752ff3299ecdcf8Variant3ServerSideEncryption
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
    public static class AutoSDKSharedb752ff3299ecdcf8Variant3ServerSideEncryptionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedb752ff3299ecdcf8Variant3ServerSideEncryption value)
        {
            return value switch
            {
                AutoSDKSharedb752ff3299ecdcf8Variant3ServerSideEncryption.Aes256 => "AES256",
                AutoSDKSharedb752ff3299ecdcf8Variant3ServerSideEncryption.Aws_kms => "aws:kms",
                AutoSDKSharedb752ff3299ecdcf8Variant3ServerSideEncryption.Aws_kms_dsse => "aws:kms:dsse",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedb752ff3299ecdcf8Variant3ServerSideEncryption? ToEnum(string value)
        {
            return value switch
            {
                "AES256" => AutoSDKSharedb752ff3299ecdcf8Variant3ServerSideEncryption.Aes256,
                "aws:kms" => AutoSDKSharedb752ff3299ecdcf8Variant3ServerSideEncryption.Aws_kms,
                "aws:kms:dsse" => AutoSDKSharedb752ff3299ecdcf8Variant3ServerSideEncryption.Aws_kms_dsse,
                _ => null,
            };
        }
    }
}