
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared6b0410b84d032651Kind
    {
        /// <summary>
        ///
        /// </summary>
        Script,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared6b0410b84d032651KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6b0410b84d032651Kind value)
        {
            return value switch
            {
                AutoSDKShared6b0410b84d032651Kind.Script => "script",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6b0410b84d032651Kind? ToEnum(string value)
        {
            return value switch
            {
                "script" => AutoSDKShared6b0410b84d032651Kind.Script,
                _ => null,
            };
        }
    }
}