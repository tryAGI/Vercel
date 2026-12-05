
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedec84696fdd3a631cPassportDeploymentType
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
    public static class AutoSDKSharedec84696fdd3a631cPassportDeploymentTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedec84696fdd3a631cPassportDeploymentType value)
        {
            return value switch
            {
                AutoSDKSharedec84696fdd3a631cPassportDeploymentType.All => "all",
                AutoSDKSharedec84696fdd3a631cPassportDeploymentType.AllExceptCustomDomains => "all_except_custom_domains",
                AutoSDKSharedec84696fdd3a631cPassportDeploymentType.Preview => "preview",
                AutoSDKSharedec84696fdd3a631cPassportDeploymentType.ProdDeploymentUrlsAndAllPreviews => "prod_deployment_urls_and_all_previews",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedec84696fdd3a631cPassportDeploymentType? ToEnum(string value)
        {
            return value switch
            {
                "all" => AutoSDKSharedec84696fdd3a631cPassportDeploymentType.All,
                "all_except_custom_domains" => AutoSDKSharedec84696fdd3a631cPassportDeploymentType.AllExceptCustomDomains,
                "preview" => AutoSDKSharedec84696fdd3a631cPassportDeploymentType.Preview,
                "prod_deployment_urls_and_all_previews" => AutoSDKSharedec84696fdd3a631cPassportDeploymentType.ProdDeploymentUrlsAndAllPreviews,
                _ => null,
            };
        }
    }
}