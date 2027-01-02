
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetStorageStoresByIdResponseStoreType
    {
        /// <summary>
        ///
        /// </summary>
        Blob,
        /// <summary>
        ///
        /// </summary>
        EdgeConfig,
        /// <summary>
        ///
        /// </summary>
        Integration,
        /// <summary>
        ///
        /// </summary>
        Postgres,
        /// <summary>
        ///
        /// </summary>
        Redis,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetStorageStoresByIdResponseStoreTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetStorageStoresByIdResponseStoreType value)
        {
            return value switch
            {
                GetStorageStoresByIdResponseStoreType.Blob => "blob",
                GetStorageStoresByIdResponseStoreType.EdgeConfig => "edge-config",
                GetStorageStoresByIdResponseStoreType.Integration => "integration",
                GetStorageStoresByIdResponseStoreType.Postgres => "postgres",
                GetStorageStoresByIdResponseStoreType.Redis => "redis",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetStorageStoresByIdResponseStoreType? ToEnum(string value)
        {
            return value switch
            {
                "blob" => GetStorageStoresByIdResponseStoreType.Blob,
                "edge-config" => GetStorageStoresByIdResponseStoreType.EdgeConfig,
                "integration" => GetStorageStoresByIdResponseStoreType.Integration,
                "postgres" => GetStorageStoresByIdResponseStoreType.Postgres,
                "redis" => GetStorageStoresByIdResponseStoreType.Redis,
                _ => null,
            };
        }
    }
}