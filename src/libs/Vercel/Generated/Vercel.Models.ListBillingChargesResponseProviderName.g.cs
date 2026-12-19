
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Always `Vercel`. Deprecated in FOCUS v1.3 but still required.<br/>
    /// Example: Vercel
    /// </summary>
    public enum ListBillingChargesResponseProviderName
    {
        /// <summary>
        ///
        /// </summary>
        Vercel,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListBillingChargesResponseProviderNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListBillingChargesResponseProviderName value)
        {
            return value switch
            {
                ListBillingChargesResponseProviderName.Vercel => "Vercel",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListBillingChargesResponseProviderName? ToEnum(string value)
        {
            return value switch
            {
                "Vercel" => ListBillingChargesResponseProviderName.Vercel,
                _ => null,
            };
        }
    }
}