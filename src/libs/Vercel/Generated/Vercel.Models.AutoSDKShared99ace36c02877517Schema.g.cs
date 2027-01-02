
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared99ace36c02877517Schema
    {
        /// <summary>
        ///
        /// </summary>
        ExperimentalServices,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared99ace36c02877517SchemaExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared99ace36c02877517Schema value)
        {
            return value switch
            {
                AutoSDKShared99ace36c02877517Schema.ExperimentalServices => "experimentalServices",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared99ace36c02877517Schema? ToEnum(string value)
        {
            return value switch
            {
                "experimentalServices" => AutoSDKShared99ace36c02877517Schema.ExperimentalServices,
                _ => null,
            };
        }
    }
}