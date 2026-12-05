
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1DeploymentType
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
    public static class AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1DeploymentTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1DeploymentType value)
        {
            return value switch
            {
                AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1DeploymentType.All => "all",
                AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1DeploymentType.AllExceptCustomDomains => "all_except_custom_domains",
                AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1DeploymentType.Preview => "preview",
                AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1DeploymentType.ProdDeploymentUrlsAndAllPreviews => "prod_deployment_urls_and_all_previews",
                AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1DeploymentType.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1DeploymentType? ToEnum(string value)
        {
            return value switch
            {
                "all" => AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1DeploymentType.All,
                "all_except_custom_domains" => AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1DeploymentType.AllExceptCustomDomains,
                "preview" => AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1DeploymentType.Preview,
                "prod_deployment_urls_and_all_previews" => AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1DeploymentType.ProdDeploymentUrlsAndAllPreviews,
                "production" => AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1DeploymentType.Production,
                _ => null,
            };
        }
    }
}