
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetProjectEnvResponseVariant3TargetItem
    {
        /// <summary>
        ///
        /// </summary>
        Development,
        /// <summary>
        ///
        /// </summary>
        Preview,
        /// <summary>
        ///
        /// </summary>
        Production,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetProjectEnvResponseVariant3TargetItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetProjectEnvResponseVariant3TargetItem value)
        {
            return value switch
            {
                GetProjectEnvResponseVariant3TargetItem.Development => "development",
                GetProjectEnvResponseVariant3TargetItem.Preview => "preview",
                GetProjectEnvResponseVariant3TargetItem.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetProjectEnvResponseVariant3TargetItem? ToEnum(string value)
        {
            return value switch
            {
                "development" => GetProjectEnvResponseVariant3TargetItem.Development,
                "preview" => GetProjectEnvResponseVariant3TargetItem.Preview,
                "production" => GetProjectEnvResponseVariant3TargetItem.Production,
                _ => null,
            };
        }
    }
}