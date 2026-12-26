
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharede7d820d8c55cab0cConfiguredBy
    {
        /// <summary>
        ///
        /// </summary>
        A,
        /// <summary>
        ///
        /// </summary>
        Cname,
        /// <summary>
        ///
        /// </summary>
        Dns01,
        /// <summary>
        ///
        /// </summary>
        Http,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharede7d820d8c55cab0cConfiguredByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharede7d820d8c55cab0cConfiguredBy value)
        {
            return value switch
            {
                AutoSDKSharede7d820d8c55cab0cConfiguredBy.A => "A",
                AutoSDKSharede7d820d8c55cab0cConfiguredBy.Cname => "CNAME",
                AutoSDKSharede7d820d8c55cab0cConfiguredBy.Dns01 => "dns-01",
                AutoSDKSharede7d820d8c55cab0cConfiguredBy.Http => "http",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharede7d820d8c55cab0cConfiguredBy? ToEnum(string value)
        {
            return value switch
            {
                "A" => AutoSDKSharede7d820d8c55cab0cConfiguredBy.A,
                "CNAME" => AutoSDKSharede7d820d8c55cab0cConfiguredBy.Cname,
                "dns-01" => AutoSDKSharede7d820d8c55cab0cConfiguredBy.Dns01,
                "http" => AutoSDKSharede7d820d8c55cab0cConfiguredBy.Http,
                _ => null,
            };
        }
    }
}