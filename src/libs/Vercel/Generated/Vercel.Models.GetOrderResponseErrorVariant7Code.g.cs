
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetOrderResponseErrorVariant7Code
    {
        /// <summary>
        ///
        /// </summary>
        DomainMismatch,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetOrderResponseErrorVariant7CodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetOrderResponseErrorVariant7Code value)
        {
            return value switch
            {
                GetOrderResponseErrorVariant7Code.DomainMismatch => "domain-mismatch",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetOrderResponseErrorVariant7Code? ToEnum(string value)
        {
            return value switch
            {
                "domain-mismatch" => GetOrderResponseErrorVariant7Code.DomainMismatch,
                _ => null,
            };
        }
    }
}