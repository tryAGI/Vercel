
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BatchDeletePageIntegrityItemsRequestVariant1Kind
    {
        /// <summary>
        ///
        /// </summary>
        Script,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BatchDeletePageIntegrityItemsRequestVariant1KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchDeletePageIntegrityItemsRequestVariant1Kind value)
        {
            return value switch
            {
                BatchDeletePageIntegrityItemsRequestVariant1Kind.Script => "script",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchDeletePageIntegrityItemsRequestVariant1Kind? ToEnum(string value)
        {
            return value switch
            {
                "script" => BatchDeletePageIntegrityItemsRequestVariant1Kind.Script,
                _ => null,
            };
        }
    }
}