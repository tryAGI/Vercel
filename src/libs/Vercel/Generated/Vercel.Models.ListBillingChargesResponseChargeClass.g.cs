
#nullable enable

namespace Vercel
{
    /// <summary>
    /// `Correction` marks a row that corrects a previously invoiced billing period. No row does, so this is always null.<br/>
    /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
    /// </summary>
    public enum ListBillingChargesResponseChargeClass
    {
        /// <summary>
        ///
        /// </summary>
        Correction,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListBillingChargesResponseChargeClassExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListBillingChargesResponseChargeClass value)
        {
            return value switch
            {
                ListBillingChargesResponseChargeClass.Correction => "Correction",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListBillingChargesResponseChargeClass? ToEnum(string value)
        {
            return value switch
            {
                "Correction" => ListBillingChargesResponseChargeClass.Correction,
                _ => null,
            };
        }
    }
}