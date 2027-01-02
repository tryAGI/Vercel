
#nullable enable

namespace Vercel
{
    /// <summary>
    /// If present, must be `"service"` for Service-to-Service HTTP bindings.
    /// </summary>
    public enum AutoSDKShared84331d48cfa725c5BindingType
    {
        /// <summary>
        ///
        /// </summary>
        Service,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared84331d48cfa725c5BindingTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared84331d48cfa725c5BindingType value)
        {
            return value switch
            {
                AutoSDKShared84331d48cfa725c5BindingType.Service => "service",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared84331d48cfa725c5BindingType? ToEnum(string value)
        {
            return value switch
            {
                "service" => AutoSDKShared84331d48cfa725c5BindingType.Service,
                _ => null,
            };
        }
    }
}