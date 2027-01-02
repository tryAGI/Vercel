
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared28527e5724c9dbe4Variant13Id
    {
        /// <summary>
        ///
        /// </summary>
        Gen,
        /// <summary>
        ///
        /// </summary>
        Java,
        /// <summary>
        ///
        /// </summary>
        Lfi,
        /// <summary>
        ///
        /// </summary>
        Ma,
        /// <summary>
        ///
        /// </summary>
        Php,
        /// <summary>
        ///
        /// </summary>
        Rce,
        /// <summary>
        ///
        /// </summary>
        Rfi,
        /// <summary>
        ///
        /// </summary>
        Sd,
        /// <summary>
        ///
        /// </summary>
        Sf,
        /// <summary>
        ///
        /// </summary>
        Sqli,
        /// <summary>
        ///
        /// </summary>
        Xss,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared28527e5724c9dbe4Variant13IdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared28527e5724c9dbe4Variant13Id value)
        {
            return value switch
            {
                AutoSDKShared28527e5724c9dbe4Variant13Id.Gen => "gen",
                AutoSDKShared28527e5724c9dbe4Variant13Id.Java => "java",
                AutoSDKShared28527e5724c9dbe4Variant13Id.Lfi => "lfi",
                AutoSDKShared28527e5724c9dbe4Variant13Id.Ma => "ma",
                AutoSDKShared28527e5724c9dbe4Variant13Id.Php => "php",
                AutoSDKShared28527e5724c9dbe4Variant13Id.Rce => "rce",
                AutoSDKShared28527e5724c9dbe4Variant13Id.Rfi => "rfi",
                AutoSDKShared28527e5724c9dbe4Variant13Id.Sd => "sd",
                AutoSDKShared28527e5724c9dbe4Variant13Id.Sf => "sf",
                AutoSDKShared28527e5724c9dbe4Variant13Id.Sqli => "sqli",
                AutoSDKShared28527e5724c9dbe4Variant13Id.Xss => "xss",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared28527e5724c9dbe4Variant13Id? ToEnum(string value)
        {
            return value switch
            {
                "gen" => AutoSDKShared28527e5724c9dbe4Variant13Id.Gen,
                "java" => AutoSDKShared28527e5724c9dbe4Variant13Id.Java,
                "lfi" => AutoSDKShared28527e5724c9dbe4Variant13Id.Lfi,
                "ma" => AutoSDKShared28527e5724c9dbe4Variant13Id.Ma,
                "php" => AutoSDKShared28527e5724c9dbe4Variant13Id.Php,
                "rce" => AutoSDKShared28527e5724c9dbe4Variant13Id.Rce,
                "rfi" => AutoSDKShared28527e5724c9dbe4Variant13Id.Rfi,
                "sd" => AutoSDKShared28527e5724c9dbe4Variant13Id.Sd,
                "sf" => AutoSDKShared28527e5724c9dbe4Variant13Id.Sf,
                "sqli" => AutoSDKShared28527e5724c9dbe4Variant13Id.Sqli,
                "xss" => AutoSDKShared28527e5724c9dbe4Variant13Id.Xss,
                _ => null,
            };
        }
    }
}