
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharede7d820d8c55cab0cEnvironment
    {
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
    public static class AutoSDKSharede7d820d8c55cab0cEnvironmentExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharede7d820d8c55cab0cEnvironment value)
        {
            return value switch
            {
                AutoSDKSharede7d820d8c55cab0cEnvironment.Preview => "preview",
                AutoSDKSharede7d820d8c55cab0cEnvironment.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharede7d820d8c55cab0cEnvironment? ToEnum(string value)
        {
            return value switch
            {
                "preview" => AutoSDKSharede7d820d8c55cab0cEnvironment.Preview,
                "production" => AutoSDKSharede7d820d8c55cab0cEnvironment.Production,
                _ => null,
            };
        }
    }
}