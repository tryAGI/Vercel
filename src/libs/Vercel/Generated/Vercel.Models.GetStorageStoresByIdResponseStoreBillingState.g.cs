
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetStorageStoresByIdResponseStoreBillingState
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Suspended,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetStorageStoresByIdResponseStoreBillingStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetStorageStoresByIdResponseStoreBillingState value)
        {
            return value switch
            {
                GetStorageStoresByIdResponseStoreBillingState.Active => "active",
                GetStorageStoresByIdResponseStoreBillingState.Suspended => "suspended",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetStorageStoresByIdResponseStoreBillingState? ToEnum(string value)
        {
            return value switch
            {
                "active" => GetStorageStoresByIdResponseStoreBillingState.Active,
                "suspended" => GetStorageStoresByIdResponseStoreBillingState.Suspended,
                _ => null,
            };
        }
    }
}