
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9PasswordProtectionDeploymentType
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
    public static class AutoSDKSharedf4ec371acca0a7c9PasswordProtectionDeploymentTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9PasswordProtectionDeploymentType value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9PasswordProtectionDeploymentType.All => "all",
                AutoSDKSharedf4ec371acca0a7c9PasswordProtectionDeploymentType.AllExceptCustomDomains => "all_except_custom_domains",
                AutoSDKSharedf4ec371acca0a7c9PasswordProtectionDeploymentType.Preview => "preview",
                AutoSDKSharedf4ec371acca0a7c9PasswordProtectionDeploymentType.ProdDeploymentUrlsAndAllPreviews => "prod_deployment_urls_and_all_previews",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9PasswordProtectionDeploymentType? ToEnum(string value)
        {
            return value switch
            {
                "all" => AutoSDKSharedf4ec371acca0a7c9PasswordProtectionDeploymentType.All,
                "all_except_custom_domains" => AutoSDKSharedf4ec371acca0a7c9PasswordProtectionDeploymentType.AllExceptCustomDomains,
                "preview" => AutoSDKSharedf4ec371acca0a7c9PasswordProtectionDeploymentType.Preview,
                "prod_deployment_urls_and_all_previews" => AutoSDKSharedf4ec371acca0a7c9PasswordProtectionDeploymentType.ProdDeploymentUrlsAndAllPreviews,
                _ => null,
            };
        }
    }
}