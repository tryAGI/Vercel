
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharede7d33d701f02471fSchema
    {
        /// <summary>
        ///
        /// </summary>
        ExperimentalServicesV2,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharede7d33d701f02471fSchemaExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharede7d33d701f02471fSchema value)
        {
            return value switch
            {
                AutoSDKSharede7d33d701f02471fSchema.ExperimentalServicesV2 => "experimentalServicesV2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharede7d33d701f02471fSchema? ToEnum(string value)
        {
            return value switch
            {
                "experimentalServicesV2" => AutoSDKSharede7d33d701f02471fSchema.ExperimentalServicesV2,
                _ => null,
            };
        }
    }
}