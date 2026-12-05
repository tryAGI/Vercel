
#nullable enable

namespace Vercel
{
    /// <summary>
    /// If present, must be `"service"` for Service-to-Service HTTP bindings.
    /// </summary>
    public enum AutoSDKShared20e1917afdeedd3fBindingType
    {
        /// <summary>
        ///
        /// </summary>
        Service,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared20e1917afdeedd3fBindingTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared20e1917afdeedd3fBindingType value)
        {
            return value switch
            {
                AutoSDKShared20e1917afdeedd3fBindingType.Service => "service",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared20e1917afdeedd3fBindingType? ToEnum(string value)
        {
            return value switch
            {
                "service" => AutoSDKShared20e1917afdeedd3fBindingType.Service,
                _ => null,
            };
        }
    }
}