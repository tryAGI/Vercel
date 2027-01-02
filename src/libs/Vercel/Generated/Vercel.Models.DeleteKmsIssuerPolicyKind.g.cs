
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The issuer policy kind.
    /// </summary>
    public enum DeleteKmsIssuerPolicyKind
    {
        /// <summary>
        ///
        /// </summary>
        AppGrant,
        /// <summary>
        ///
        /// </summary>
        ConnexGrant,
        /// <summary>
        ///
        /// </summary>
        IntegrationTokensGrant,
        /// <summary>
        ///
        /// </summary>
        OidcGrant,
        /// <summary>
        ///
        /// </summary>
        ProjectGrant,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeleteKmsIssuerPolicyKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteKmsIssuerPolicyKind value)
        {
            return value switch
            {
                DeleteKmsIssuerPolicyKind.AppGrant => "app-grant",
                DeleteKmsIssuerPolicyKind.ConnexGrant => "connex-grant",
                DeleteKmsIssuerPolicyKind.IntegrationTokensGrant => "integration-tokens-grant",
                DeleteKmsIssuerPolicyKind.OidcGrant => "oidc-grant",
                DeleteKmsIssuerPolicyKind.ProjectGrant => "project-grant",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteKmsIssuerPolicyKind? ToEnum(string value)
        {
            return value switch
            {
                "app-grant" => DeleteKmsIssuerPolicyKind.AppGrant,
                "connex-grant" => DeleteKmsIssuerPolicyKind.ConnexGrant,
                "integration-tokens-grant" => DeleteKmsIssuerPolicyKind.IntegrationTokensGrant,
                "oidc-grant" => DeleteKmsIssuerPolicyKind.OidcGrant,
                "project-grant" => DeleteKmsIssuerPolicyKind.ProjectGrant,
                _ => null,
            };
        }
    }
}