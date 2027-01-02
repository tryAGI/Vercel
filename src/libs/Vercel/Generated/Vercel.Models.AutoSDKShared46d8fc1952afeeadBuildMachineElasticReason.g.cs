
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason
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
    public static class AutoSDKShared46d8fc1952afeeadBuildMachineElasticReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason value)
        {
            return value switch
            {
                AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.BasicFloor => "basic-floor",
                AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.BuildTimeoutFailure => "build-timeout-failure",
                AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.EnospcFailure => "enospc-failure",
                AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.EnterpriseFloor => "enterprise-floor",
                AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.HighPeakDisk => "high-peak-disk",
                AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.HighPeakMemory => "high-peak-memory",
                AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.LongBuildDuration => "long-build-duration",
                AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.LowUtilization => "low-utilization",
                AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.OomFailure => "oom-failure",
                AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.ShortBuildDuration => "short-build-duration",
                AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.SustainedHighCpu => "sustained-high-cpu",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason? ToEnum(string value)
        {
            return value switch
            {
                "basic-floor" => AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.BasicFloor,
                "build-timeout-failure" => AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.BuildTimeoutFailure,
                "enospc-failure" => AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.EnospcFailure,
                "enterprise-floor" => AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.EnterpriseFloor,
                "high-peak-disk" => AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.HighPeakDisk,
                "high-peak-memory" => AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.HighPeakMemory,
                "long-build-duration" => AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.LongBuildDuration,
                "low-utilization" => AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.LowUtilization,
                "oom-failure" => AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.OomFailure,
                "short-build-duration" => AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.ShortBuildDuration,
                "sustained-high-cpu" => AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason.SustainedHighCpu,
                _ => null,
            };
        }
    }
}