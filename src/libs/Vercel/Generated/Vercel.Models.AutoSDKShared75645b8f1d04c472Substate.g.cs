
#nullable enable

namespace Vercel
{
    /// <summary>
    /// When set to `PAUSED`, the rollout is frozen at the current percentage until continued.
    /// </summary>
    public enum AutoSDKShared75645b8f1d04c472Substate
    {
        /// <summary>
        ///
        /// </summary>
        Paused,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared75645b8f1d04c472SubstateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared75645b8f1d04c472Substate value)
        {
            return value switch
            {
                AutoSDKShared75645b8f1d04c472Substate.Paused => "PAUSED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared75645b8f1d04c472Substate? ToEnum(string value)
        {
            return value switch
            {
                "PAUSED" => AutoSDKShared75645b8f1d04c472Substate.Paused,
                _ => null,
            };
        }
    }
}