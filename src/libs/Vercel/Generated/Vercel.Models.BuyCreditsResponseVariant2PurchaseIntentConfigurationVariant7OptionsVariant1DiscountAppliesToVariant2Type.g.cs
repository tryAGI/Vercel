
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BuyCreditsResponseVariant2PurchaseIntentConfigurationVariant7OptionsVariant1DiscountAppliesToVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Items,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BuyCreditsResponseVariant2PurchaseIntentConfigurationVariant7OptionsVariant1DiscountAppliesToVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BuyCreditsResponseVariant2PurchaseIntentConfigurationVariant7OptionsVariant1DiscountAppliesToVariant2Type value)
        {
            return value switch
            {
                BuyCreditsResponseVariant2PurchaseIntentConfigurationVariant7OptionsVariant1DiscountAppliesToVariant2Type.Items => "items",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BuyCreditsResponseVariant2PurchaseIntentConfigurationVariant7OptionsVariant1DiscountAppliesToVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "items" => BuyCreditsResponseVariant2PurchaseIntentConfigurationVariant7OptionsVariant1DiscountAppliesToVariant2Type.Items,
                _ => null,
            };
        }
    }
}