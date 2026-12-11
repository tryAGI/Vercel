
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared2586402c61a23706BotIdRouteMethod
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
    public static class AutoSDKShared2586402c61a23706BotIdRouteMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared2586402c61a23706BotIdRouteMethod value)
        {
            return value switch
            {
                AutoSDKShared2586402c61a23706BotIdRouteMethod.Multiply => "*",
                AutoSDKShared2586402c61a23706BotIdRouteMethod.Delete => "DELETE",
                AutoSDKShared2586402c61a23706BotIdRouteMethod.Get => "GET",
                AutoSDKShared2586402c61a23706BotIdRouteMethod.Head => "HEAD",
                AutoSDKShared2586402c61a23706BotIdRouteMethod.Options => "OPTIONS",
                AutoSDKShared2586402c61a23706BotIdRouteMethod.Patch => "PATCH",
                AutoSDKShared2586402c61a23706BotIdRouteMethod.Post => "POST",
                AutoSDKShared2586402c61a23706BotIdRouteMethod.Put => "PUT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared2586402c61a23706BotIdRouteMethod? ToEnum(string value)
        {
            return value switch
            {
                "*" => AutoSDKShared2586402c61a23706BotIdRouteMethod.Multiply,
                "DELETE" => AutoSDKShared2586402c61a23706BotIdRouteMethod.Delete,
                "GET" => AutoSDKShared2586402c61a23706BotIdRouteMethod.Get,
                "HEAD" => AutoSDKShared2586402c61a23706BotIdRouteMethod.Head,
                "OPTIONS" => AutoSDKShared2586402c61a23706BotIdRouteMethod.Options,
                "PATCH" => AutoSDKShared2586402c61a23706BotIdRouteMethod.Patch,
                "POST" => AutoSDKShared2586402c61a23706BotIdRouteMethod.Post,
                "PUT" => AutoSDKShared2586402c61a23706BotIdRouteMethod.Put,
                _ => null,
            };
        }
    }
}