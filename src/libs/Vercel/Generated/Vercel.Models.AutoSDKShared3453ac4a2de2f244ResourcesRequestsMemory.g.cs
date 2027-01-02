
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared3453ac4a2de2f244ResourcesRequestsMemory
    {
        /// <summary>
        ///
        /// </summary>
        x1Gi,
        /// <summary>
        ///
        /// </summary>
        x2Gi,
        /// <summary>
        ///
        /// </summary>
        x4Gi,
        /// <summary>
        ///
        /// </summary>
        x8Gi,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared3453ac4a2de2f244ResourcesRequestsMemoryExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared3453ac4a2de2f244ResourcesRequestsMemory value)
        {
            return value switch
            {
                AutoSDKShared3453ac4a2de2f244ResourcesRequestsMemory.x1Gi => "1Gi",
                AutoSDKShared3453ac4a2de2f244ResourcesRequestsMemory.x2Gi => "2Gi",
                AutoSDKShared3453ac4a2de2f244ResourcesRequestsMemory.x4Gi => "4Gi",
                AutoSDKShared3453ac4a2de2f244ResourcesRequestsMemory.x8Gi => "8Gi",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared3453ac4a2de2f244ResourcesRequestsMemory? ToEnum(string value)
        {
            return value switch
            {
                "1Gi" => AutoSDKShared3453ac4a2de2f244ResourcesRequestsMemory.x1Gi,
                "2Gi" => AutoSDKShared3453ac4a2de2f244ResourcesRequestsMemory.x2Gi,
                "4Gi" => AutoSDKShared3453ac4a2de2f244ResourcesRequestsMemory.x4Gi,
                "8Gi" => AutoSDKShared3453ac4a2de2f244ResourcesRequestsMemory.x8Gi,
                _ => null,
            };
        }
    }
}