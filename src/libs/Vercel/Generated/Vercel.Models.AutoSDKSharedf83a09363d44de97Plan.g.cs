
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf83a09363d44de97Plan
    {
        /// <summary>
        ///
        /// </summary>
        Enterprise,
        /// <summary>
        ///
        /// </summary>
        Hobby,
        /// <summary>
        ///
        /// </summary>
        Pro,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf83a09363d44de97PlanExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf83a09363d44de97Plan value)
        {
            return value switch
            {
                AutoSDKSharedf83a09363d44de97Plan.Enterprise => "enterprise",
                AutoSDKSharedf83a09363d44de97Plan.Hobby => "hobby",
                AutoSDKSharedf83a09363d44de97Plan.Pro => "pro",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf83a09363d44de97Plan? ToEnum(string value)
        {
            return value switch
            {
                "enterprise" => AutoSDKSharedf83a09363d44de97Plan.Enterprise,
                "hobby" => AutoSDKSharedf83a09363d44de97Plan.Hobby,
                "pro" => AutoSDKSharedf83a09363d44de97Plan.Pro,
                _ => null,
            };
        }
    }
}