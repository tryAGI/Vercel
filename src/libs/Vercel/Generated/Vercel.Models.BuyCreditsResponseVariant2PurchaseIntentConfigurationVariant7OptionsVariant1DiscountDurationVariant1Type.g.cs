
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BuyCreditsResponseVariant2PurchaseIntentConfigurationVariant7OptionsVariant1DiscountDurationVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Cycles,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BuyCreditsResponseVariant2PurchaseIntentConfigurationVariant7OptionsVariant1DiscountDurationVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BuyCreditsResponseVariant2PurchaseIntentConfigurationVariant7OptionsVariant1DiscountDurationVariant1Type value)
        {
            return value switch
            {
                BuyCreditsResponseVariant2PurchaseIntentConfigurationVariant7OptionsVariant1DiscountDurationVariant1Type.Cycles => "cycles",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BuyCreditsResponseVariant2PurchaseIntentConfigurationVariant7OptionsVariant1DiscountDurationVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "cycles" => BuyCreditsResponseVariant2PurchaseIntentConfigurationVariant7OptionsVariant1DiscountDurationVariant1Type.Cycles,
                _ => null,
            };
        }
    }
}