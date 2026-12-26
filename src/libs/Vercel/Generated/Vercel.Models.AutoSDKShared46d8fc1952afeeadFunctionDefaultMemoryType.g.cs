
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryType
    {
        /// <summary>
        ///
        /// </summary>
        Performance,
        /// <summary>
        ///
        /// </summary>
        PerformanceXl,
        /// <summary>
        ///
        /// </summary>
        Standard,
        /// <summary>
        ///
        /// </summary>
        StandardLegacy,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryType value)
        {
            return value switch
            {
                AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryType.Performance => "performance",
                AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryType.PerformanceXl => "performance_xl",
                AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryType.Standard => "standard",
                AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryType.StandardLegacy => "standard_legacy",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryType? ToEnum(string value)
        {
            return value switch
            {
                "performance" => AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryType.Performance,
                "performance_xl" => AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryType.PerformanceXl,
                "standard" => AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryType.Standard,
                "standard_legacy" => AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryType.StandardLegacy,
                _ => null,
            };
        }
    }
}