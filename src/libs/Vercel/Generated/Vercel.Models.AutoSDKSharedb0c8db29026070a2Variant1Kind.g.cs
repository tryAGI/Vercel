
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedb0c8db29026070a2Variant1Kind
    {
        /// <summary>
        ///
        /// </summary>
        Script,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedb0c8db29026070a2Variant1KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedb0c8db29026070a2Variant1Kind value)
        {
            return value switch
            {
                AutoSDKSharedb0c8db29026070a2Variant1Kind.Script => "script",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedb0c8db29026070a2Variant1Kind? ToEnum(string value)
        {
            return value switch
            {
                "script" => AutoSDKSharedb0c8db29026070a2Variant1Kind.Script,
                _ => null,
            };
        }
    }
}