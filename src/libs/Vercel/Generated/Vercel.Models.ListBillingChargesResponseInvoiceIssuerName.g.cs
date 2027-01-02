
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Always `Vercel`<br/>
    /// Example: Vercel
    /// </summary>
    public enum ListBillingChargesResponseInvoiceIssuerName
    {
        /// <summary>
        ///
        /// </summary>
        Vercel,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListBillingChargesResponseInvoiceIssuerNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListBillingChargesResponseInvoiceIssuerName value)
        {
            return value switch
            {
                ListBillingChargesResponseInvoiceIssuerName.Vercel => "Vercel",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListBillingChargesResponseInvoiceIssuerName? ToEnum(string value)
        {
            return value switch
            {
                "Vercel" => ListBillingChargesResponseInvoiceIssuerName.Vercel,
                _ => null,
            };
        }
    }
}