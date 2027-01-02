
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShareddee6bee196956e41Status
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
    public static class AutoSDKShareddee6bee196956e41StatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShareddee6bee196956e41Status value)
        {
            return value switch
            {
                AutoSDKShareddee6bee196956e41Status.Disabled => "disabled",
                AutoSDKShareddee6bee196956e41Status.Enabled => "enabled",
                AutoSDKShareddee6bee196956e41Status.Errored => "errored",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShareddee6bee196956e41Status? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => AutoSDKShareddee6bee196956e41Status.Disabled,
                "enabled" => AutoSDKShareddee6bee196956e41Status.Enabled,
                "errored" => AutoSDKShareddee6bee196956e41Status.Errored,
                _ => null,
            };
        }
    }
}