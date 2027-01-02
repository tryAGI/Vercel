
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateStorageStoresBlobResponseStoreType
    {
        /// <summary>
        ///
        /// </summary>
        Blob,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateStorageStoresBlobResponseStoreTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateStorageStoresBlobResponseStoreType value)
        {
            return value switch
            {
                CreateStorageStoresBlobResponseStoreType.Blob => "blob",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateStorageStoresBlobResponseStoreType? ToEnum(string value)
        {
            return value switch
            {
                "blob" => CreateStorageStoresBlobResponseStoreType.Blob,
                _ => null,
            };
        }
    }
}