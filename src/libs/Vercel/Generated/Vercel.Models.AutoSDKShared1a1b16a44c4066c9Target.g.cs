
#nullable enable

namespace Vercel
{
    /// <summary>
    /// If defined, either `staging` if a staging alias in the format `&lt;project&gt;.&lt;team&gt;.now.sh` was assigned upon creation, or `production` if the aliases from `alias` were assigned. `null` value indicates the "preview" deployment.<br/>
    /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
    /// </summary>
    public enum AutoSDKShared1a1b16a44c4066c9Target
    {
        /// <summary>
        ///
        /// </summary>
        Production,
        /// <summary>
        ///
        /// </summary>
        Staging,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared1a1b16a44c4066c9TargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1a1b16a44c4066c9Target value)
        {
            return value switch
            {
                AutoSDKShared1a1b16a44c4066c9Target.Production => "production",
                AutoSDKShared1a1b16a44c4066c9Target.Staging => "staging",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1a1b16a44c4066c9Target? ToEnum(string value)
        {
            return value switch
            {
                "production" => AutoSDKShared1a1b16a44c4066c9Target.Production,
                "staging" => AutoSDKShared1a1b16a44c4066c9Target.Staging,
                _ => null,
            };
        }
    }
}