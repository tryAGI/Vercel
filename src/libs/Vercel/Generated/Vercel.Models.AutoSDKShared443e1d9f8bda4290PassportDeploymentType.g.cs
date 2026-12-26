
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared443e1d9f8bda4290PassportDeploymentType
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
    public static class AutoSDKShared443e1d9f8bda4290PassportDeploymentTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared443e1d9f8bda4290PassportDeploymentType value)
        {
            return value switch
            {
                AutoSDKShared443e1d9f8bda4290PassportDeploymentType.All => "all",
                AutoSDKShared443e1d9f8bda4290PassportDeploymentType.AllExceptCustomDomains => "all_except_custom_domains",
                AutoSDKShared443e1d9f8bda4290PassportDeploymentType.Preview => "preview",
                AutoSDKShared443e1d9f8bda4290PassportDeploymentType.ProdDeploymentUrlsAndAllPreviews => "prod_deployment_urls_and_all_previews",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared443e1d9f8bda4290PassportDeploymentType? ToEnum(string value)
        {
            return value switch
            {
                "all" => AutoSDKShared443e1d9f8bda4290PassportDeploymentType.All,
                "all_except_custom_domains" => AutoSDKShared443e1d9f8bda4290PassportDeploymentType.AllExceptCustomDomains,
                "preview" => AutoSDKShared443e1d9f8bda4290PassportDeploymentType.Preview,
                "prod_deployment_urls_and_all_previews" => AutoSDKShared443e1d9f8bda4290PassportDeploymentType.ProdDeploymentUrlsAndAllPreviews,
                _ => null,
            };
        }
    }
}