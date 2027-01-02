
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Default Value: allow
    /// </summary>
    public enum PutPageIntegrityConfigRequestNewResourceBlockingPolicy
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
    public static class PutPageIntegrityConfigRequestNewResourceBlockingPolicyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutPageIntegrityConfigRequestNewResourceBlockingPolicy value)
        {
            return value switch
            {
                PutPageIntegrityConfigRequestNewResourceBlockingPolicy.Allow => "allow",
                PutPageIntegrityConfigRequestNewResourceBlockingPolicy.Block => "block",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutPageIntegrityConfigRequestNewResourceBlockingPolicy? ToEnum(string value)
        {
            return value switch
            {
                "allow" => PutPageIntegrityConfigRequestNewResourceBlockingPolicy.Allow,
                "block" => PutPageIntegrityConfigRequestNewResourceBlockingPolicy.Block,
                _ => null,
            };
        }
    }
}