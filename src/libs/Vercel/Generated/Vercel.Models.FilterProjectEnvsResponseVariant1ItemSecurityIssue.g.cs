
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum FilterProjectEnvsResponseVariant1ItemSecurityIssue
    {
        /// <summary>
        ///
        /// </summary>
        FlagsSecretNeedsSplit,
        /// <summary>
        ///
        /// </summary>
        ReadableSecret,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FilterProjectEnvsResponseVariant1ItemSecurityIssueExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FilterProjectEnvsResponseVariant1ItemSecurityIssue value)
        {
            return value switch
            {
                FilterProjectEnvsResponseVariant1ItemSecurityIssue.FlagsSecretNeedsSplit => "flags-secret-needs-split",
                FilterProjectEnvsResponseVariant1ItemSecurityIssue.ReadableSecret => "readable-secret",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FilterProjectEnvsResponseVariant1ItemSecurityIssue? ToEnum(string value)
        {
            return value switch
            {
                "flags-secret-needs-split" => FilterProjectEnvsResponseVariant1ItemSecurityIssue.FlagsSecretNeedsSplit,
                "readable-secret" => FilterProjectEnvsResponseVariant1ItemSecurityIssue.ReadableSecret,
                _ => null,
            };
        }
    }
}