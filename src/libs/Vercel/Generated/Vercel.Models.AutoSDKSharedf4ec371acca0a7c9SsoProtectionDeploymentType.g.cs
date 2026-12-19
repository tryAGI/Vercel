
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9SsoProtectionDeploymentType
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
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf4ec371acca0a7c9SsoProtectionDeploymentTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9SsoProtectionDeploymentType value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9SsoProtectionDeploymentType.All => "all",
                AutoSDKSharedf4ec371acca0a7c9SsoProtectionDeploymentType.AllExceptCustomDomains => "all_except_custom_domains",
                AutoSDKSharedf4ec371acca0a7c9SsoProtectionDeploymentType.Preview => "preview",
                AutoSDKSharedf4ec371acca0a7c9SsoProtectionDeploymentType.ProdDeploymentUrlsAndAllPreviews => "prod_deployment_urls_and_all_previews",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9SsoProtectionDeploymentType? ToEnum(string value)
        {
            return value switch
            {
                "all" => AutoSDKSharedf4ec371acca0a7c9SsoProtectionDeploymentType.All,
                "all_except_custom_domains" => AutoSDKSharedf4ec371acca0a7c9SsoProtectionDeploymentType.AllExceptCustomDomains,
                "preview" => AutoSDKSharedf4ec371acca0a7c9SsoProtectionDeploymentType.Preview,
                "prod_deployment_urls_and_all_previews" => AutoSDKSharedf4ec371acca0a7c9SsoProtectionDeploymentType.ProdDeploymentUrlsAndAllPreviews,
                _ => null,
            };
        }
    }
}