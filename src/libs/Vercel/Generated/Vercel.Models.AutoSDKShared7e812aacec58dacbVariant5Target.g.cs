
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7e812aacec58dacbVariant5Target
    {
        /// <summary>
        ///
        /// </summary>
        VercelOtelTracesDb,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared7e812aacec58dacbVariant5TargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7e812aacec58dacbVariant5Target value)
        {
            return value switch
            {
                AutoSDKShared7e812aacec58dacbVariant5Target.VercelOtelTracesDb => "vercel-otel-traces-db",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7e812aacec58dacbVariant5Target? ToEnum(string value)
        {
            return value switch
            {
                "vercel-otel-traces-db" => AutoSDKShared7e812aacec58dacbVariant5Target.VercelOtelTracesDb,
                _ => null,
            };
        }
    }
}