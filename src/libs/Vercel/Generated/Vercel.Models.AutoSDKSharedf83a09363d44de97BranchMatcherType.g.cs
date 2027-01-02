
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of matching to perform
    /// </summary>
    public enum AutoSDKSharedf83a09363d44de97BranchMatcherType
    {
        /// <summary>
        ///
        /// </summary>
        EndsWith,
        /// <summary>
        ///
        /// </summary>
        Equals,
        /// <summary>
        ///
        /// </summary>
        StartsWith,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf83a09363d44de97BranchMatcherTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf83a09363d44de97BranchMatcherType value)
        {
            return value switch
            {
                AutoSDKSharedf83a09363d44de97BranchMatcherType.EndsWith => "endsWith",
                AutoSDKSharedf83a09363d44de97BranchMatcherType.Equals => "equals",
                AutoSDKSharedf83a09363d44de97BranchMatcherType.StartsWith => "startsWith",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf83a09363d44de97BranchMatcherType? ToEnum(string value)
        {
            return value switch
            {
                "endsWith" => AutoSDKSharedf83a09363d44de97BranchMatcherType.EndsWith,
                "equals" => AutoSDKSharedf83a09363d44de97BranchMatcherType.Equals,
                "startsWith" => AutoSDKSharedf83a09363d44de97BranchMatcherType.StartsWith,
                _ => null,
            };
        }
    }
}