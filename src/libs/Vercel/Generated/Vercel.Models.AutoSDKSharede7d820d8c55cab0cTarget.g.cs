
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharede7d820d8c55cab0cTarget
    {
        /// <summary>
        ///
        /// </summary>
        Preview,
        /// <summary>
        ///
        /// </summary>
        Production,
        /// <summary>
        ///
        /// </summary>
        Staging,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharede7d820d8c55cab0cTargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharede7d820d8c55cab0cTarget value)
        {
            return value switch
            {
                AutoSDKSharede7d820d8c55cab0cTarget.Preview => "PREVIEW",
                AutoSDKSharede7d820d8c55cab0cTarget.Production => "PRODUCTION",
                AutoSDKSharede7d820d8c55cab0cTarget.Staging => "STAGING",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharede7d820d8c55cab0cTarget? ToEnum(string value)
        {
            return value switch
            {
                "PREVIEW" => AutoSDKSharede7d820d8c55cab0cTarget.Preview,
                "PRODUCTION" => AutoSDKSharede7d820d8c55cab0cTarget.Production,
                "STAGING" => AutoSDKSharede7d820d8c55cab0cTarget.Staging,
                _ => null,
            };
        }
    }
}