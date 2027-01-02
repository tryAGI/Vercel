
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf83a09363d44de97ReadySubstate
    {
        /// <summary>
        ///
        /// </summary>
        Promoted,
        /// <summary>
        ///
        /// </summary>
        Rolling,
        /// <summary>
        ///
        /// </summary>
        Staged,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf83a09363d44de97ReadySubstateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf83a09363d44de97ReadySubstate value)
        {
            return value switch
            {
                AutoSDKSharedf83a09363d44de97ReadySubstate.Promoted => "PROMOTED",
                AutoSDKSharedf83a09363d44de97ReadySubstate.Rolling => "ROLLING",
                AutoSDKSharedf83a09363d44de97ReadySubstate.Staged => "STAGED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf83a09363d44de97ReadySubstate? ToEnum(string value)
        {
            return value switch
            {
                "PROMOTED" => AutoSDKSharedf83a09363d44de97ReadySubstate.Promoted,
                "ROLLING" => AutoSDKSharedf83a09363d44de97ReadySubstate.Rolling,
                "STAGED" => AutoSDKSharedf83a09363d44de97ReadySubstate.Staged,
                _ => null,
            };
        }
    }
}