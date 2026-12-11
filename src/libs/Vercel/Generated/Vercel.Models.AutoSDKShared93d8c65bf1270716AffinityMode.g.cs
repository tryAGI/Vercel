
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared93d8c65bf1270716AffinityMode
    {
        /// <summary>
        ///
        /// </summary>
        Strict,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared93d8c65bf1270716AffinityModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared93d8c65bf1270716AffinityMode value)
        {
            return value switch
            {
                AutoSDKShared93d8c65bf1270716AffinityMode.Strict => "strict",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared93d8c65bf1270716AffinityMode? ToEnum(string value)
        {
            return value switch
            {
                "strict" => AutoSDKShared93d8c65bf1270716AffinityMode.Strict,
                _ => null,
            };
        }
    }
}