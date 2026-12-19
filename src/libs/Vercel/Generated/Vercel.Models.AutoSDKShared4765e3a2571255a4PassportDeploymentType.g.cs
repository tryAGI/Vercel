
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared4765e3a2571255a4PassportDeploymentType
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
    public static class AutoSDKShared4765e3a2571255a4PassportDeploymentTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared4765e3a2571255a4PassportDeploymentType value)
        {
            return value switch
            {
                AutoSDKShared4765e3a2571255a4PassportDeploymentType.All => "all",
                AutoSDKShared4765e3a2571255a4PassportDeploymentType.AllExceptCustomDomains => "all_except_custom_domains",
                AutoSDKShared4765e3a2571255a4PassportDeploymentType.Preview => "preview",
                AutoSDKShared4765e3a2571255a4PassportDeploymentType.ProdDeploymentUrlsAndAllPreviews => "prod_deployment_urls_and_all_previews",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared4765e3a2571255a4PassportDeploymentType? ToEnum(string value)
        {
            return value switch
            {
                "all" => AutoSDKShared4765e3a2571255a4PassportDeploymentType.All,
                "all_except_custom_domains" => AutoSDKShared4765e3a2571255a4PassportDeploymentType.AllExceptCustomDomains,
                "preview" => AutoSDKShared4765e3a2571255a4PassportDeploymentType.Preview,
                "prod_deployment_urls_and_all_previews" => AutoSDKShared4765e3a2571255a4PassportDeploymentType.ProdDeploymentUrlsAndAllPreviews,
                _ => null,
            };
        }
    }
}