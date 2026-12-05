
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Always `Vercel`<br/>
    /// Example: Vercel
    /// </summary>
    public enum ListBillingChargesResponseHostProviderName
    {
        /// <summary>
        ///
        /// </summary>
        Vercel,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListBillingChargesResponseHostProviderNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListBillingChargesResponseHostProviderName value)
        {
            return value switch
            {
                ListBillingChargesResponseHostProviderName.Vercel => "Vercel",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListBillingChargesResponseHostProviderName? ToEnum(string value)
        {
            return value switch
            {
                "Vercel" => ListBillingChargesResponseHostProviderName.Vercel,
                _ => null,
            };
        }
    }
}