
#nullable enable

namespace Vercel
{
    /// <summary>
    /// If present, must be `"service"` for Service-to-Service HTTP bindings.
    /// </summary>
    public enum AutoSDKShared54ca3eda09dbb5e1BindingType
    {
        /// <summary>
        ///
        /// </summary>
        Service,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared54ca3eda09dbb5e1BindingTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared54ca3eda09dbb5e1BindingType value)
        {
            return value switch
            {
                AutoSDKShared54ca3eda09dbb5e1BindingType.Service => "service",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared54ca3eda09dbb5e1BindingType? ToEnum(string value)
        {
            return value switch
            {
                "service" => AutoSDKShared54ca3eda09dbb5e1BindingType.Service,
                _ => null,
            };
        }
    }
}