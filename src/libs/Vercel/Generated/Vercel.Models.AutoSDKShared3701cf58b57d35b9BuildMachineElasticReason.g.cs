
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason
    {
        /// <summary>
        ///
        /// </summary>
        BasicFloor,
        /// <summary>
        ///
        /// </summary>
        BuildTimeoutFailure,
        /// <summary>
        ///
        /// </summary>
        EnospcFailure,
        /// <summary>
        ///
        /// </summary>
        EnterpriseFloor,
        /// <summary>
        ///
        /// </summary>
        HighPeakDisk,
        /// <summary>
        ///
        /// </summary>
        HighPeakMemory,
        /// <summary>
        ///
        /// </summary>
        LongBuildDuration,
        /// <summary>
        ///
        /// </summary>
        LowUtilization,
        /// <summary>
        ///
        /// </summary>
        OomFailure,
        /// <summary>
        ///
        /// </summary>
        ShortBuildDuration,
        /// <summary>
        ///
        /// </summary>
        SustainedHighCpu,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared3701cf58b57d35b9BuildMachineElasticReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason value)
        {
            return value switch
            {
                AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.BasicFloor => "basic-floor",
                AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.BuildTimeoutFailure => "build-timeout-failure",
                AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.EnospcFailure => "enospc-failure",
                AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.EnterpriseFloor => "enterprise-floor",
                AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.HighPeakDisk => "high-peak-disk",
                AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.HighPeakMemory => "high-peak-memory",
                AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.LongBuildDuration => "long-build-duration",
                AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.LowUtilization => "low-utilization",
                AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.OomFailure => "oom-failure",
                AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.ShortBuildDuration => "short-build-duration",
                AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.SustainedHighCpu => "sustained-high-cpu",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason? ToEnum(string value)
        {
            return value switch
            {
                "basic-floor" => AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.BasicFloor,
                "build-timeout-failure" => AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.BuildTimeoutFailure,
                "enospc-failure" => AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.EnospcFailure,
                "enterprise-floor" => AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.EnterpriseFloor,
                "high-peak-disk" => AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.HighPeakDisk,
                "high-peak-memory" => AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.HighPeakMemory,
                "long-build-duration" => AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.LongBuildDuration,
                "low-utilization" => AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.LowUtilization,
                "oom-failure" => AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.OomFailure,
                "short-build-duration" => AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.ShortBuildDuration,
                "sustained-high-cpu" => AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason.SustainedHighCpu,
                _ => null,
            };
        }
    }
}