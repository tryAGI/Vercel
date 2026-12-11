
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShareda1ea6871f65f1aacAlgorithm
    {
        /// <summary>
        ///
        /// </summary>
        Es256,
        /// <summary>
        ///
        /// </summary>
        Es384,
        /// <summary>
        ///
        /// </summary>
        Es512,
        /// <summary>
        ///
        /// </summary>
        Ps256,
        /// <summary>
        ///
        /// </summary>
        Ps384,
        /// <summary>
        ///
        /// </summary>
        Ps512,
        /// <summary>
        ///
        /// </summary>
        Rs256,
        /// <summary>
        ///
        /// </summary>
        Rs384,
        /// <summary>
        ///
        /// </summary>
        Rs512,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShareda1ea6871f65f1aacAlgorithmExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShareda1ea6871f65f1aacAlgorithm value)
        {
            return value switch
            {
                AutoSDKShareda1ea6871f65f1aacAlgorithm.Es256 => "ES256",
                AutoSDKShareda1ea6871f65f1aacAlgorithm.Es384 => "ES384",
                AutoSDKShareda1ea6871f65f1aacAlgorithm.Es512 => "ES512",
                AutoSDKShareda1ea6871f65f1aacAlgorithm.Ps256 => "PS256",
                AutoSDKShareda1ea6871f65f1aacAlgorithm.Ps384 => "PS384",
                AutoSDKShareda1ea6871f65f1aacAlgorithm.Ps512 => "PS512",
                AutoSDKShareda1ea6871f65f1aacAlgorithm.Rs256 => "RS256",
                AutoSDKShareda1ea6871f65f1aacAlgorithm.Rs384 => "RS384",
                AutoSDKShareda1ea6871f65f1aacAlgorithm.Rs512 => "RS512",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShareda1ea6871f65f1aacAlgorithm? ToEnum(string value)
        {
            return value switch
            {
                "ES256" => AutoSDKShareda1ea6871f65f1aacAlgorithm.Es256,
                "ES384" => AutoSDKShareda1ea6871f65f1aacAlgorithm.Es384,
                "ES512" => AutoSDKShareda1ea6871f65f1aacAlgorithm.Es512,
                "PS256" => AutoSDKShareda1ea6871f65f1aacAlgorithm.Ps256,
                "PS384" => AutoSDKShareda1ea6871f65f1aacAlgorithm.Ps384,
                "PS512" => AutoSDKShareda1ea6871f65f1aacAlgorithm.Ps512,
                "RS256" => AutoSDKShareda1ea6871f65f1aacAlgorithm.Rs256,
                "RS384" => AutoSDKShareda1ea6871f65f1aacAlgorithm.Rs384,
                "RS512" => AutoSDKShareda1ea6871f65f1aacAlgorithm.Rs512,
                _ => null,
            };
        }
    }
}