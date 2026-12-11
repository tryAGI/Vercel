
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateIntegrationStoreDirectResponseStoreCapabilitiesAvailableCredentialType
    {
        /// <summary>
        ///
        /// </summary>
        Oidc,
        /// <summary>
        ///
        /// </summary>
        Static,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateIntegrationStoreDirectResponseStoreCapabilitiesAvailableCredentialTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateIntegrationStoreDirectResponseStoreCapabilitiesAvailableCredentialType value)
        {
            return value switch
            {
                CreateIntegrationStoreDirectResponseStoreCapabilitiesAvailableCredentialType.Oidc => "oidc",
                CreateIntegrationStoreDirectResponseStoreCapabilitiesAvailableCredentialType.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateIntegrationStoreDirectResponseStoreCapabilitiesAvailableCredentialType? ToEnum(string value)
        {
            return value switch
            {
                "oidc" => CreateIntegrationStoreDirectResponseStoreCapabilitiesAvailableCredentialType.Oidc,
                "static" => CreateIntegrationStoreDirectResponseStoreCapabilitiesAvailableCredentialType.Static,
                _ => null,
            };
        }
    }
}