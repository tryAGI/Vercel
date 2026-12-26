
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared46d8fc1952afeeadBuildMachineElasticTransitionDirection
    {
        /// <summary>
        ///
        /// </summary>
        Downgrade,
        /// <summary>
        ///
        /// </summary>
        Upgrade,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared46d8fc1952afeeadBuildMachineElasticTransitionDirectionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared46d8fc1952afeeadBuildMachineElasticTransitionDirection value)
        {
            return value switch
            {
                AutoSDKShared46d8fc1952afeeadBuildMachineElasticTransitionDirection.Downgrade => "downgrade",
                AutoSDKShared46d8fc1952afeeadBuildMachineElasticTransitionDirection.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared46d8fc1952afeeadBuildMachineElasticTransitionDirection? ToEnum(string value)
        {
            return value switch
            {
                "downgrade" => AutoSDKShared46d8fc1952afeeadBuildMachineElasticTransitionDirection.Downgrade,
                "upgrade" => AutoSDKShared46d8fc1952afeeadBuildMachineElasticTransitionDirection.Upgrade,
                _ => null,
            };
        }
    }
}