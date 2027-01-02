
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPageIntegrityScriptSrcPreviewNewResourceBlockingPolicy
    {
        /// <summary>
        ///
        /// </summary>
        Allow,
        /// <summary>
        ///
        /// </summary>
        Block,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetPageIntegrityScriptSrcPreviewNewResourceBlockingPolicyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityScriptSrcPreviewNewResourceBlockingPolicy value)
        {
            return value switch
            {
                GetPageIntegrityScriptSrcPreviewNewResourceBlockingPolicy.Allow => "allow",
                GetPageIntegrityScriptSrcPreviewNewResourceBlockingPolicy.Block => "block",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityScriptSrcPreviewNewResourceBlockingPolicy? ToEnum(string value)
        {
            return value switch
            {
                "allow" => GetPageIntegrityScriptSrcPreviewNewResourceBlockingPolicy.Allow,
                "block" => GetPageIntegrityScriptSrcPreviewNewResourceBlockingPolicy.Block,
                _ => null,
            };
        }
    }
}