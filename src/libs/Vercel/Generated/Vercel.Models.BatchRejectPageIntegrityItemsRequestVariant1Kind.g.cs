
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BatchRejectPageIntegrityItemsRequestVariant1Kind
    {
        /// <summary>
        ///
        /// </summary>
        Script,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BatchRejectPageIntegrityItemsRequestVariant1KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchRejectPageIntegrityItemsRequestVariant1Kind value)
        {
            return value switch
            {
                BatchRejectPageIntegrityItemsRequestVariant1Kind.Script => "script",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchRejectPageIntegrityItemsRequestVariant1Kind? ToEnum(string value)
        {
            return value switch
            {
                "script" => BatchRejectPageIntegrityItemsRequestVariant1Kind.Script,
                _ => null,
            };
        }
    }
}