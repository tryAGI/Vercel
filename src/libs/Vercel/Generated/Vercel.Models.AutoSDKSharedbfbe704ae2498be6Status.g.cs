
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedbfbe704ae2498be6Status
    {
        /// <summary>
        ///
        /// </summary>
        Disabled,
        /// <summary>
        ///
        /// </summary>
        Enabled,
        /// <summary>
        ///
        /// </summary>
        Errored,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedbfbe704ae2498be6StatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedbfbe704ae2498be6Status value)
        {
            return value switch
            {
                AutoSDKSharedbfbe704ae2498be6Status.Disabled => "disabled",
                AutoSDKSharedbfbe704ae2498be6Status.Enabled => "enabled",
                AutoSDKSharedbfbe704ae2498be6Status.Errored => "errored",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedbfbe704ae2498be6Status? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => AutoSDKSharedbfbe704ae2498be6Status.Disabled,
                "enabled" => AutoSDKSharedbfbe704ae2498be6Status.Enabled,
                "errored" => AutoSDKSharedbfbe704ae2498be6Status.Errored,
                _ => null,
            };
        }
    }
}