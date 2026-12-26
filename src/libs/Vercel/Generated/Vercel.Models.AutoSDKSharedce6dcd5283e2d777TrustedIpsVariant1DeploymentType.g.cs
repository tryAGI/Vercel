
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1DeploymentType
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        AllExceptCustomDomains,
        /// <summary>
        ///
        /// </summary>
        Preview,
        /// <summary>
        ///
        /// </summary>
        ProdDeploymentUrlsAndAllPreviews,
        /// <summary>
        ///
        /// </summary>
        Production,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1DeploymentTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1DeploymentType value)
        {
            return value switch
            {
                AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1DeploymentType.All => "all",
                AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1DeploymentType.AllExceptCustomDomains => "all_except_custom_domains",
                AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1DeploymentType.Preview => "preview",
                AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1DeploymentType.ProdDeploymentUrlsAndAllPreviews => "prod_deployment_urls_and_all_previews",
                AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1DeploymentType.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1DeploymentType? ToEnum(string value)
        {
            return value switch
            {
                "all" => AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1DeploymentType.All,
                "all_except_custom_domains" => AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1DeploymentType.AllExceptCustomDomains,
                "preview" => AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1DeploymentType.Preview,
                "prod_deployment_urls_and_all_previews" => AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1DeploymentType.ProdDeploymentUrlsAndAllPreviews,
                "production" => AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1DeploymentType.Production,
                _ => null,
            };
        }
    }
}