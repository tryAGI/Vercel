
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant2DeploymentType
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
    public static class AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant2DeploymentTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant2DeploymentType value)
        {
            return value switch
            {
                AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant2DeploymentType.All => "all",
                AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant2DeploymentType.AllExceptCustomDomains => "all_except_custom_domains",
                AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant2DeploymentType.Preview => "preview",
                AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant2DeploymentType.ProdDeploymentUrlsAndAllPreviews => "prod_deployment_urls_and_all_previews",
                AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant2DeploymentType.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant2DeploymentType? ToEnum(string value)
        {
            return value switch
            {
                "all" => AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant2DeploymentType.All,
                "all_except_custom_domains" => AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant2DeploymentType.AllExceptCustomDomains,
                "preview" => AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant2DeploymentType.Preview,
                "prod_deployment_urls_and_all_previews" => AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant2DeploymentType.ProdDeploymentUrlsAndAllPreviews,
                "production" => AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant2DeploymentType.Production,
                _ => null,
            };
        }
    }
}