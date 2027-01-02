
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared4eeb2998202898cfPlan
    {
        /// <summary>
        ///
        /// </summary>
        Enterprise,
        /// <summary>
        ///
        /// </summary>
        Hobby,
        /// <summary>
        ///
        /// </summary>
        Pro,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared4eeb2998202898cfPlanExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared4eeb2998202898cfPlan value)
        {
            return value switch
            {
                AutoSDKShared4eeb2998202898cfPlan.Enterprise => "enterprise",
                AutoSDKShared4eeb2998202898cfPlan.Hobby => "hobby",
                AutoSDKShared4eeb2998202898cfPlan.Pro => "pro",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared4eeb2998202898cfPlan? ToEnum(string value)
        {
            return value switch
            {
                "enterprise" => AutoSDKShared4eeb2998202898cfPlan.Enterprise,
                "hobby" => AutoSDKShared4eeb2998202898cfPlan.Hobby,
                "pro" => AutoSDKShared4eeb2998202898cfPlan.Pro,
                _ => null,
            };
        }
    }
}