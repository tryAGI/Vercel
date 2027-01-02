
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Informational marker for a system-owned default drain.
    /// </summary>
    public enum AutoSDKShareddee6bee196956e41SourceVariant1DefaultFor
    {
        /// <summary>
        ///
        /// </summary>
        EveTracing,
        /// <summary>
        ///
        /// </summary>
        NextjsTracing,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShareddee6bee196956e41SourceVariant1DefaultForExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShareddee6bee196956e41SourceVariant1DefaultFor value)
        {
            return value switch
            {
                AutoSDKShareddee6bee196956e41SourceVariant1DefaultFor.EveTracing => "eve-tracing",
                AutoSDKShareddee6bee196956e41SourceVariant1DefaultFor.NextjsTracing => "nextjs-tracing",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShareddee6bee196956e41SourceVariant1DefaultFor? ToEnum(string value)
        {
            return value switch
            {
                "eve-tracing" => AutoSDKShareddee6bee196956e41SourceVariant1DefaultFor.EveTracing,
                "nextjs-tracing" => AutoSDKShareddee6bee196956e41SourceVariant1DefaultFor.NextjsTracing,
                _ => null,
            };
        }
    }
}