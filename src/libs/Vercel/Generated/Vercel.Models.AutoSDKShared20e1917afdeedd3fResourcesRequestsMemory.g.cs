
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared20e1917afdeedd3fResourcesRequestsMemory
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
    public static class AutoSDKShared20e1917afdeedd3fResourcesRequestsMemoryExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared20e1917afdeedd3fResourcesRequestsMemory value)
        {
            return value switch
            {
                AutoSDKShared20e1917afdeedd3fResourcesRequestsMemory.x1Gi => "1Gi",
                AutoSDKShared20e1917afdeedd3fResourcesRequestsMemory.x2Gi => "2Gi",
                AutoSDKShared20e1917afdeedd3fResourcesRequestsMemory.x4Gi => "4Gi",
                AutoSDKShared20e1917afdeedd3fResourcesRequestsMemory.x8Gi => "8Gi",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared20e1917afdeedd3fResourcesRequestsMemory? ToEnum(string value)
        {
            return value switch
            {
                "1Gi" => AutoSDKShared20e1917afdeedd3fResourcesRequestsMemory.x1Gi,
                "2Gi" => AutoSDKShared20e1917afdeedd3fResourcesRequestsMemory.x2Gi,
                "4Gi" => AutoSDKShared20e1917afdeedd3fResourcesRequestsMemory.x4Gi,
                "8Gi" => AutoSDKShared20e1917afdeedd3fResourcesRequestsMemory.x8Gi,
                _ => null,
            };
        }
    }
}