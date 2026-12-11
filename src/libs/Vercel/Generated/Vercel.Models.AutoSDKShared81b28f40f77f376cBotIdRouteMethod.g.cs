
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared81b28f40f77f376cBotIdRouteMethod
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
    public static class AutoSDKShared81b28f40f77f376cBotIdRouteMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared81b28f40f77f376cBotIdRouteMethod value)
        {
            return value switch
            {
                AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Multiply => "*",
                AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Delete => "DELETE",
                AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Get => "GET",
                AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Head => "HEAD",
                AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Options => "OPTIONS",
                AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Patch => "PATCH",
                AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Post => "POST",
                AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Put => "PUT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared81b28f40f77f376cBotIdRouteMethod? ToEnum(string value)
        {
            return value switch
            {
                "*" => AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Multiply,
                "DELETE" => AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Delete,
                "GET" => AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Get,
                "HEAD" => AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Head,
                "OPTIONS" => AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Options,
                "PATCH" => AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Patch,
                "POST" => AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Post,
                "PUT" => AutoSDKShared81b28f40f77f376cBotIdRouteMethod.Put,
                _ => null,
            };
        }
    }
}