
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPageIntegrityConfigResponseNewResourceBlockingPolicy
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
    public static class GetPageIntegrityConfigResponseNewResourceBlockingPolicyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityConfigResponseNewResourceBlockingPolicy value)
        {
            return value switch
            {
                GetPageIntegrityConfigResponseNewResourceBlockingPolicy.Allow => "allow",
                GetPageIntegrityConfigResponseNewResourceBlockingPolicy.Block => "block",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityConfigResponseNewResourceBlockingPolicy? ToEnum(string value)
        {
            return value switch
            {
                "allow" => GetPageIntegrityConfigResponseNewResourceBlockingPolicy.Allow,
                "block" => GetPageIntegrityConfigResponseNewResourceBlockingPolicy.Block,
                _ => null,
            };
        }
    }
}