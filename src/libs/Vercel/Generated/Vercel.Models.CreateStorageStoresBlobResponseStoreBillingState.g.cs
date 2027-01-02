
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateStorageStoresBlobResponseStoreBillingState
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
    public static class CreateStorageStoresBlobResponseStoreBillingStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateStorageStoresBlobResponseStoreBillingState value)
        {
            return value switch
            {
                CreateStorageStoresBlobResponseStoreBillingState.Active => "active",
                CreateStorageStoresBlobResponseStoreBillingState.Suspended => "suspended",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateStorageStoresBlobResponseStoreBillingState? ToEnum(string value)
        {
            return value switch
            {
                "active" => CreateStorageStoresBlobResponseStoreBillingState.Active,
                "suspended" => CreateStorageStoresBlobResponseStoreBillingState.Suspended,
                _ => null,
            };
        }
    }
}