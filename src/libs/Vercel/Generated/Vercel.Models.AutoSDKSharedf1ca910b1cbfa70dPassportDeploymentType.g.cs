
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf1ca910b1cbfa70dPassportDeploymentType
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
    public static class AutoSDKSharedf1ca910b1cbfa70dPassportDeploymentTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf1ca910b1cbfa70dPassportDeploymentType value)
        {
            return value switch
            {
                AutoSDKSharedf1ca910b1cbfa70dPassportDeploymentType.All => "all",
                AutoSDKSharedf1ca910b1cbfa70dPassportDeploymentType.AllExceptCustomDomains => "all_except_custom_domains",
                AutoSDKSharedf1ca910b1cbfa70dPassportDeploymentType.Preview => "preview",
                AutoSDKSharedf1ca910b1cbfa70dPassportDeploymentType.ProdDeploymentUrlsAndAllPreviews => "prod_deployment_urls_and_all_previews",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf1ca910b1cbfa70dPassportDeploymentType? ToEnum(string value)
        {
            return value switch
            {
                "all" => AutoSDKSharedf1ca910b1cbfa70dPassportDeploymentType.All,
                "all_except_custom_domains" => AutoSDKSharedf1ca910b1cbfa70dPassportDeploymentType.AllExceptCustomDomains,
                "preview" => AutoSDKSharedf1ca910b1cbfa70dPassportDeploymentType.Preview,
                "prod_deployment_urls_and_all_previews" => AutoSDKSharedf1ca910b1cbfa70dPassportDeploymentType.ProdDeploymentUrlsAndAllPreviews,
                _ => null,
            };
        }
    }
}