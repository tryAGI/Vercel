
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetOrderResponseErrorVariant4Code
    {
        /// <summary>
        ///
        /// </summary>
        PriceMismatch,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetOrderResponseErrorVariant4CodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetOrderResponseErrorVariant4Code value)
        {
            return value switch
            {
                GetOrderResponseErrorVariant4Code.PriceMismatch => "price-mismatch",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetOrderResponseErrorVariant4Code? ToEnum(string value)
        {
            return value switch
            {
                "price-mismatch" => GetOrderResponseErrorVariant4Code.PriceMismatch,
                _ => null,
            };
        }
    }
}