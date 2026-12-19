
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7e812aacec58dacbVariant4ServerSideEncryption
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
    public static class AutoSDKShared7e812aacec58dacbVariant4ServerSideEncryptionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7e812aacec58dacbVariant4ServerSideEncryption value)
        {
            return value switch
            {
                AutoSDKShared7e812aacec58dacbVariant4ServerSideEncryption.Aes256 => "AES256",
                AutoSDKShared7e812aacec58dacbVariant4ServerSideEncryption.Aws_kms => "aws:kms",
                AutoSDKShared7e812aacec58dacbVariant4ServerSideEncryption.Aws_kms_dsse => "aws:kms:dsse",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7e812aacec58dacbVariant4ServerSideEncryption? ToEnum(string value)
        {
            return value switch
            {
                "AES256" => AutoSDKShared7e812aacec58dacbVariant4ServerSideEncryption.Aes256,
                "aws:kms" => AutoSDKShared7e812aacec58dacbVariant4ServerSideEncryption.Aws_kms,
                "aws:kms:dsse" => AutoSDKShared7e812aacec58dacbVariant4ServerSideEncryption.Aws_kms_dsse,
                _ => null,
            };
        }
    }
}