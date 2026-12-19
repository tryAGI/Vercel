
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum DeletePageIntegrityResourceRequestType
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
    public static class DeletePageIntegrityResourceRequestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeletePageIntegrityResourceRequestType value)
        {
            return value switch
            {
                DeletePageIntegrityResourceRequestType.ConnectSrc => "connectSrc",
                DeletePageIntegrityResourceRequestType.Header => "header",
                DeletePageIntegrityResourceRequestType.Script => "script",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeletePageIntegrityResourceRequestType? ToEnum(string value)
        {
            return value switch
            {
                "connectSrc" => DeletePageIntegrityResourceRequestType.ConnectSrc,
                "header" => DeletePageIntegrityResourceRequestType.Header,
                "script" => DeletePageIntegrityResourceRequestType.Script,
                _ => null,
            };
        }
    }
}