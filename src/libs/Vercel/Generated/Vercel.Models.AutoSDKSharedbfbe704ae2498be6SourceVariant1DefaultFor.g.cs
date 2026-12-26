
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Informational marker for a system-owned default drain.
    /// </summary>
    public enum AutoSDKSharedbfbe704ae2498be6SourceVariant1DefaultFor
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
    public static class AutoSDKSharedbfbe704ae2498be6SourceVariant1DefaultForExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedbfbe704ae2498be6SourceVariant1DefaultFor value)
        {
            return value switch
            {
                AutoSDKSharedbfbe704ae2498be6SourceVariant1DefaultFor.EveTracing => "eve-tracing",
                AutoSDKSharedbfbe704ae2498be6SourceVariant1DefaultFor.NextjsTracing => "nextjs-tracing",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedbfbe704ae2498be6SourceVariant1DefaultFor? ToEnum(string value)
        {
            return value switch
            {
                "eve-tracing" => AutoSDKSharedbfbe704ae2498be6SourceVariant1DefaultFor.EveTracing,
                "nextjs-tracing" => AutoSDKSharedbfbe704ae2498be6SourceVariant1DefaultFor.NextjsTracing,
                _ => null,
            };
        }
    }
}