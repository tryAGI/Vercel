
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShareda1ea6871f65f1aacPolicieVariant3Kind
    {
        /// <summary>
        ///
        /// </summary>
        IntegrationTokensGrant,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShareda1ea6871f65f1aacPolicieVariant3KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShareda1ea6871f65f1aacPolicieVariant3Kind value)
        {
            return value switch
            {
                AutoSDKShareda1ea6871f65f1aacPolicieVariant3Kind.IntegrationTokensGrant => "integration-tokens-grant",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShareda1ea6871f65f1aacPolicieVariant3Kind? ToEnum(string value)
        {
            return value switch
            {
                "integration-tokens-grant" => AutoSDKShareda1ea6871f65f1aacPolicieVariant3Kind.IntegrationTokensGrant,
                _ => null,
            };
        }
    }
}