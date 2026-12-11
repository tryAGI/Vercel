
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod
    {
        /// <summary>
        ///
        /// </summary>
        Multiply,
        /// <summary>
        ///
        /// </summary>
        Delete,
        /// <summary>
        ///
        /// </summary>
        Get,
        /// <summary>
        ///
        /// </summary>
        Head,
        /// <summary>
        ///
        /// </summary>
        Options,
        /// <summary>
        ///
        /// </summary>
        Patch,
        /// <summary>
        ///
        /// </summary>
        Post,
        /// <summary>
        ///
        /// </summary>
        Put,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedd7a4595290a1a84dBotIdRouteMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod value)
        {
            return value switch
            {
                AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Multiply => "*",
                AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Delete => "DELETE",
                AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Get => "GET",
                AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Head => "HEAD",
                AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Options => "OPTIONS",
                AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Patch => "PATCH",
                AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Post => "POST",
                AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Put => "PUT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod? ToEnum(string value)
        {
            return value switch
            {
                "*" => AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Multiply,
                "DELETE" => AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Delete,
                "GET" => AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Get,
                "HEAD" => AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Head,
                "OPTIONS" => AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Options,
                "PATCH" => AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Patch,
                "POST" => AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Post,
                "PUT" => AutoSDKSharedd7a4595290a1a84dBotIdRouteMethod.Put,
                _ => null,
            };
        }
    }
}