
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateIntegrationStoreDirectResponseStoreProductGuideCredentialTypeItem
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
    public static class CreateIntegrationStoreDirectResponseStoreProductGuideCredentialTypeItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateIntegrationStoreDirectResponseStoreProductGuideCredentialTypeItem value)
        {
            return value switch
            {
                CreateIntegrationStoreDirectResponseStoreProductGuideCredentialTypeItem.Oidc => "oidc",
                CreateIntegrationStoreDirectResponseStoreProductGuideCredentialTypeItem.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateIntegrationStoreDirectResponseStoreProductGuideCredentialTypeItem? ToEnum(string value)
        {
            return value switch
            {
                "oidc" => CreateIntegrationStoreDirectResponseStoreProductGuideCredentialTypeItem.Oidc,
                "static" => CreateIntegrationStoreDirectResponseStoreProductGuideCredentialTypeItem.Static,
                _ => null,
            };
        }
    }
}