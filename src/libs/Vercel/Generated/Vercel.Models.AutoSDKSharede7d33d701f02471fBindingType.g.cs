
#nullable enable

namespace Vercel
{
    /// <summary>
    /// If present, must be `"service"` for Service-to-Service HTTP bindings.
    /// </summary>
    public enum AutoSDKSharede7d33d701f02471fBindingType
    {
        /// <summary>
        ///
        /// </summary>
        Service,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharede7d33d701f02471fBindingTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharede7d33d701f02471fBindingType value)
        {
            return value switch
            {
                AutoSDKSharede7d33d701f02471fBindingType.Service => "service",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharede7d33d701f02471fBindingType? ToEnum(string value)
        {
            return value switch
            {
                "service" => AutoSDKSharede7d33d701f02471fBindingType.Service,
                _ => null,
            };
        }
    }
}