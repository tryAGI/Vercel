
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf9b8a32b928ca3f1PassportDeploymentType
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
    public static class AutoSDKSharedf9b8a32b928ca3f1PassportDeploymentTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf9b8a32b928ca3f1PassportDeploymentType value)
        {
            return value switch
            {
                AutoSDKSharedf9b8a32b928ca3f1PassportDeploymentType.All => "all",
                AutoSDKSharedf9b8a32b928ca3f1PassportDeploymentType.AllExceptCustomDomains => "all_except_custom_domains",
                AutoSDKSharedf9b8a32b928ca3f1PassportDeploymentType.Preview => "preview",
                AutoSDKSharedf9b8a32b928ca3f1PassportDeploymentType.ProdDeploymentUrlsAndAllPreviews => "prod_deployment_urls_and_all_previews",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf9b8a32b928ca3f1PassportDeploymentType? ToEnum(string value)
        {
            return value switch
            {
                "all" => AutoSDKSharedf9b8a32b928ca3f1PassportDeploymentType.All,
                "all_except_custom_domains" => AutoSDKSharedf9b8a32b928ca3f1PassportDeploymentType.AllExceptCustomDomains,
                "preview" => AutoSDKSharedf9b8a32b928ca3f1PassportDeploymentType.Preview,
                "prod_deployment_urls_and_all_previews" => AutoSDKSharedf9b8a32b928ca3f1PassportDeploymentType.ProdDeploymentUrlsAndAllPreviews,
                _ => null,
            };
        }
    }
}