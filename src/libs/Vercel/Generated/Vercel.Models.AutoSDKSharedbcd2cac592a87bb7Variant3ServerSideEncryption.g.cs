
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Default Value: AES256
    /// </summary>
    public enum AutoSDKSharedbcd2cac592a87bb7Variant3ServerSideEncryption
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
    public static class AutoSDKSharedbcd2cac592a87bb7Variant3ServerSideEncryptionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedbcd2cac592a87bb7Variant3ServerSideEncryption value)
        {
            return value switch
            {
                AutoSDKSharedbcd2cac592a87bb7Variant3ServerSideEncryption.Aes256 => "AES256",
                AutoSDKSharedbcd2cac592a87bb7Variant3ServerSideEncryption.Aws_kms => "aws:kms",
                AutoSDKSharedbcd2cac592a87bb7Variant3ServerSideEncryption.Aws_kms_dsse => "aws:kms:dsse",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedbcd2cac592a87bb7Variant3ServerSideEncryption? ToEnum(string value)
        {
            return value switch
            {
                "AES256" => AutoSDKSharedbcd2cac592a87bb7Variant3ServerSideEncryption.Aes256,
                "aws:kms" => AutoSDKSharedbcd2cac592a87bb7Variant3ServerSideEncryption.Aws_kms,
                "aws:kms:dsse" => AutoSDKSharedbcd2cac592a87bb7Variant3ServerSideEncryption.Aws_kms_dsse,
                _ => null,
            };
        }
    }
}