
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7ea5917ad1f09105Schema
    {
        /// <summary>
        ///
        /// </summary>
        ExperimentalServices,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared7ea5917ad1f09105SchemaExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7ea5917ad1f09105Schema value)
        {
            return value switch
            {
                AutoSDKShared7ea5917ad1f09105Schema.ExperimentalServices => "experimentalServices",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7ea5917ad1f09105Schema? ToEnum(string value)
        {
            return value switch
            {
                "experimentalServices" => AutoSDKShared7ea5917ad1f09105Schema.ExperimentalServices,
                _ => null,
            };
        }
    }
}