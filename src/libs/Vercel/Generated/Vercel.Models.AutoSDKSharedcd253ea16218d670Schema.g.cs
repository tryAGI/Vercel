
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedcd253ea16218d670Schema
    {
        /// <summary>
        ///
        /// </summary>
        ExperimentalServices,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedcd253ea16218d670SchemaExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedcd253ea16218d670Schema value)
        {
            return value switch
            {
                AutoSDKSharedcd253ea16218d670Schema.ExperimentalServices => "experimentalServices",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedcd253ea16218d670Schema? ToEnum(string value)
        {
            return value switch
            {
                "experimentalServices" => AutoSDKSharedcd253ea16218d670Schema.ExperimentalServices,
                _ => null,
            };
        }
    }
}