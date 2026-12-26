
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum MintIntegrationResourceTokenResponseTokenType
    {
        /// <summary>
        ///
        /// </summary>
        Bearer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MintIntegrationResourceTokenResponseTokenTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MintIntegrationResourceTokenResponseTokenType value)
        {
            return value switch
            {
                MintIntegrationResourceTokenResponseTokenType.Bearer => "bearer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MintIntegrationResourceTokenResponseTokenType? ToEnum(string value)
        {
            return value switch
            {
                "bearer" => MintIntegrationResourceTokenResponseTokenType.Bearer,
                _ => null,
            };
        }
    }
}