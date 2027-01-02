
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutPageIntegrityConfigResponseNewResourceBlockingPolicy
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
    public static class PutPageIntegrityConfigResponseNewResourceBlockingPolicyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutPageIntegrityConfigResponseNewResourceBlockingPolicy value)
        {
            return value switch
            {
                PutPageIntegrityConfigResponseNewResourceBlockingPolicy.Allow => "allow",
                PutPageIntegrityConfigResponseNewResourceBlockingPolicy.Block => "block",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutPageIntegrityConfigResponseNewResourceBlockingPolicy? ToEnum(string value)
        {
            return value switch
            {
                "allow" => PutPageIntegrityConfigResponseNewResourceBlockingPolicy.Allow,
                "block" => PutPageIntegrityConfigResponseNewResourceBlockingPolicy.Block,
                _ => null,
            };
        }
    }
}