
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Where `credentialTypes` come from: `resource` when the resource has its own, `integration` for the integration's default, `global` for Vercel's default. Unless `resource`, the resource follows that default and Update Resource can set its own.
    /// </summary>
    public enum GetIntegrationResourceResponseCredentialTypesSource
    {
        /// <summary>
        /// `resource` when the resource has its own, `integration` for the integration's default, `global` for Vercel's default. Unless `resource`, the resource follows that default and Update Resource can set its own.
        /// </summary>
        Global,
        /// <summary>
        /// `resource` when the resource has its own, `integration` for the integration's default, `global` for Vercel's default. Unless `resource`, the resource follows that default and Update Resource can set its own.
        /// </summary>
        Integration,
        /// <summary>
        /// `resource` when the resource has its own, `integration` for the integration's default, `global` for Vercel's default. Unless `resource`, the resource follows that default and Update Resource can set its own.
        /// </summary>
        Resource,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetIntegrationResourceResponseCredentialTypesSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetIntegrationResourceResponseCredentialTypesSource value)
        {
            return value switch
            {
                GetIntegrationResourceResponseCredentialTypesSource.Global => "global",
                GetIntegrationResourceResponseCredentialTypesSource.Integration => "integration",
                GetIntegrationResourceResponseCredentialTypesSource.Resource => "resource",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetIntegrationResourceResponseCredentialTypesSource? ToEnum(string value)
        {
            return value switch
            {
                "global" => GetIntegrationResourceResponseCredentialTypesSource.Global,
                "integration" => GetIntegrationResourceResponseCredentialTypesSource.Integration,
                "resource" => GetIntegrationResourceResponseCredentialTypesSource.Resource,
                _ => null,
            };
        }
    }
}