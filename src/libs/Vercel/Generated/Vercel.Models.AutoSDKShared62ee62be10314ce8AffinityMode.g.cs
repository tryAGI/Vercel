
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared62ee62be10314ce8AffinityMode
    {
        /// <summary>
        ///
        /// </summary>
        Strict,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared62ee62be10314ce8AffinityModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared62ee62be10314ce8AffinityMode value)
        {
            return value switch
            {
                AutoSDKShared62ee62be10314ce8AffinityMode.Strict => "strict",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared62ee62be10314ce8AffinityMode? ToEnum(string value)
        {
            return value switch
            {
                "strict" => AutoSDKShared62ee62be10314ce8AffinityMode.Strict,
                _ => null,
            };
        }
    }
}