
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The current state of the rolling release<br/>
    /// Example: ACTIVE
    /// </summary>
    public enum AutoSDKShared75645b8f1d04c472State
    {
        /// <summary>
        ///
        /// </summary>
        Aborted,
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Complete,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared75645b8f1d04c472StateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared75645b8f1d04c472State value)
        {
            return value switch
            {
                AutoSDKShared75645b8f1d04c472State.Aborted => "ABORTED",
                AutoSDKShared75645b8f1d04c472State.Active => "ACTIVE",
                AutoSDKShared75645b8f1d04c472State.Complete => "COMPLETE",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared75645b8f1d04c472State? ToEnum(string value)
        {
            return value switch
            {
                "ABORTED" => AutoSDKShared75645b8f1d04c472State.Aborted,
                "ACTIVE" => AutoSDKShared75645b8f1d04c472State.Active,
                "COMPLETE" => AutoSDKShared75645b8f1d04c472State.Complete,
                _ => null,
            };
        }
    }
}