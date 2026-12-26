
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared69f36e3093969a4fAffinityMode
    {
        /// <summary>
        ///
        /// </summary>
        Strict,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared69f36e3093969a4fAffinityModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared69f36e3093969a4fAffinityMode value)
        {
            return value switch
            {
                AutoSDKShared69f36e3093969a4fAffinityMode.Strict => "strict",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared69f36e3093969a4fAffinityMode? ToEnum(string value)
        {
            return value switch
            {
                "strict" => AutoSDKShared69f36e3093969a4fAffinityMode.Strict,
                _ => null,
            };
        }
    }
}