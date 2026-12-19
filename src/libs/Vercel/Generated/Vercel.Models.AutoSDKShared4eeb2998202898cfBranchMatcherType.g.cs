
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of matching to perform
    /// </summary>
    public enum AutoSDKShared4eeb2998202898cfBranchMatcherType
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
    public static class AutoSDKShared4eeb2998202898cfBranchMatcherTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared4eeb2998202898cfBranchMatcherType value)
        {
            return value switch
            {
                AutoSDKShared4eeb2998202898cfBranchMatcherType.EndsWith => "endsWith",
                AutoSDKShared4eeb2998202898cfBranchMatcherType.Equals => "equals",
                AutoSDKShared4eeb2998202898cfBranchMatcherType.StartsWith => "startsWith",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared4eeb2998202898cfBranchMatcherType? ToEnum(string value)
        {
            return value switch
            {
                "endsWith" => AutoSDKShared4eeb2998202898cfBranchMatcherType.EndsWith,
                "equals" => AutoSDKShared4eeb2998202898cfBranchMatcherType.Equals,
                "startsWith" => AutoSDKShared4eeb2998202898cfBranchMatcherType.StartsWith,
                _ => null,
            };
        }
    }
}