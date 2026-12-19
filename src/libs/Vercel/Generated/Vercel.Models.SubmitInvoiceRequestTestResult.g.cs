
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Optional simulated payment outcome webhook to emit after `marketplace.invoice.created` (delivering `marketplace.invoice.overdue` requires overdue webhooks to be enabled for the integration).
    /// </summary>
    public enum SubmitInvoiceRequestTestResult
    {
        /// <summary>
        ///
        /// </summary>
        Notpaid,
        /// <summary>
        ///
        /// </summary>
        Overdue,
        /// <summary>
        ///
        /// </summary>
        Paid,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SubmitInvoiceRequestTestResultExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SubmitInvoiceRequestTestResult value)
        {
            return value switch
            {
                SubmitInvoiceRequestTestResult.Notpaid => "notpaid",
                SubmitInvoiceRequestTestResult.Overdue => "overdue",
                SubmitInvoiceRequestTestResult.Paid => "paid",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SubmitInvoiceRequestTestResult? ToEnum(string value)
        {
            return value switch
            {
                "notpaid" => SubmitInvoiceRequestTestResult.Notpaid,
                "overdue" => SubmitInvoiceRequestTestResult.Overdue,
                "paid" => SubmitInvoiceRequestTestResult.Paid,
                _ => null,
            };
        }
    }
}