
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ListPageIntegrityItemsKind
    {
        /// <summary>
        ///
        /// </summary>
        ConnectSrc,
        /// <summary>
        ///
        /// </summary>
        Header,
        /// <summary>
        ///
        /// </summary>
        Script,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListPageIntegrityItemsKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListPageIntegrityItemsKind value)
        {
            return value switch
            {
                ListPageIntegrityItemsKind.ConnectSrc => "connectSrc",
                ListPageIntegrityItemsKind.Header => "header",
                ListPageIntegrityItemsKind.Script => "script",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListPageIntegrityItemsKind? ToEnum(string value)
        {
            return value switch
            {
                "connectSrc" => ListPageIntegrityItemsKind.ConnectSrc,
                "header" => ListPageIntegrityItemsKind.Header,
                "script" => ListPageIntegrityItemsKind.Script,
                _ => null,
            };
        }
    }
}