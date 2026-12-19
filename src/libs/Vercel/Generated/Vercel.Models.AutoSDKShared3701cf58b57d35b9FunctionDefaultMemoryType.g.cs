
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryType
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
    public static class AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryType value)
        {
            return value switch
            {
                AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryType.Performance => "performance",
                AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryType.PerformanceXl => "performance_xl",
                AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryType.Standard => "standard",
                AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryType.StandardLegacy => "standard_legacy",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryType? ToEnum(string value)
        {
            return value switch
            {
                "performance" => AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryType.Performance,
                "performance_xl" => AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryType.PerformanceXl,
                "standard" => AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryType.Standard,
                "standard_legacy" => AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryType.StandardLegacy,
                _ => null,
            };
        }
    }
}