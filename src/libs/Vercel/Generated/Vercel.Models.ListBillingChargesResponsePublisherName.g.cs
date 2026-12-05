
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Always `Vercel`. Deprecated in FOCUS v1.3 but still required.<br/>
    /// Example: Vercel
    /// </summary>
    public enum ListBillingChargesResponsePublisherName
    {
        /// <summary>
        ///
        /// </summary>
        Vercel,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListBillingChargesResponsePublisherNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListBillingChargesResponsePublisherName value)
        {
            return value switch
            {
                ListBillingChargesResponsePublisherName.Vercel => "Vercel",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListBillingChargesResponsePublisherName? ToEnum(string value)
        {
            return value switch
            {
                "Vercel" => ListBillingChargesResponsePublisherName.Vercel,
                _ => null,
            };
        }
    }
}