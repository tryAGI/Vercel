
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared4eeb2998202898cfType
    {
        /// <summary>
        ///
        /// </summary>
        Lambdas,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared4eeb2998202898cfTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared4eeb2998202898cfType value)
        {
            return value switch
            {
                AutoSDKShared4eeb2998202898cfType.Lambdas => "LAMBDAS",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared4eeb2998202898cfType? ToEnum(string value)
        {
            return value switch
            {
                "LAMBDAS" => AutoSDKShared4eeb2998202898cfType.Lambdas,
                _ => null,
            };
        }
    }
}