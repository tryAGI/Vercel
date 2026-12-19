
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The credential types the resource accepts: `static` for long-lived secrets, `oidc` for Vercel resource OIDC tokens
    /// </summary>
    public enum GetIntegrationResourceResponseCredentialType
    {
        /// <summary>
        /// `static` for long-lived secrets, `oidc` for Vercel resource OIDC tokens
        /// </summary>
        Oidc,
        /// <summary>
        /// `static` for long-lived secrets, `oidc` for Vercel resource OIDC tokens
        /// </summary>
        Static,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetIntegrationResourceResponseCredentialTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetIntegrationResourceResponseCredentialType value)
        {
            return value switch
            {
                GetIntegrationResourceResponseCredentialType.Oidc => "oidc",
                GetIntegrationResourceResponseCredentialType.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetIntegrationResourceResponseCredentialType? ToEnum(string value)
        {
            return value switch
            {
                "oidc" => GetIntegrationResourceResponseCredentialType.Oidc,
                "static" => GetIntegrationResourceResponseCredentialType.Static,
                _ => null,
            };
        }
    }
}