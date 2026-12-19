
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion
    {
        /// <summary>
        ///
        /// </summary>
        Arn1,
        /// <summary>
        ///
        /// </summary>
        Bom1,
        /// <summary>
        ///
        /// </summary>
        Cdg1,
        /// <summary>
        ///
        /// </summary>
        Cle1,
        /// <summary>
        ///
        /// </summary>
        Cpt1,
        /// <summary>
        ///
        /// </summary>
        Dub1,
        /// <summary>
        ///
        /// </summary>
        Fra1,
        /// <summary>
        ///
        /// </summary>
        Gru1,
        /// <summary>
        ///
        /// </summary>
        Hkg1,
        /// <summary>
        ///
        /// </summary>
        Hnd1,
        /// <summary>
        ///
        /// </summary>
        Iad1,
        /// <summary>
        ///
        /// </summary>
        Icn1,
        /// <summary>
        ///
        /// </summary>
        Kix1,
        /// <summary>
        ///
        /// </summary>
        Lhr1,
        /// <summary>
        ///
        /// </summary>
        Pdx1,
        /// <summary>
        ///
        /// </summary>
        Sfo1,
        /// <summary>
        ///
        /// </summary>
        Sin1,
        /// <summary>
        ///
        /// </summary>
        Syd1,
        /// <summary>
        ///
        /// </summary>
        Yul1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Arn1 => "arn1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Bom1 => "bom1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Cdg1 => "cdg1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Cle1 => "cle1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Cpt1 => "cpt1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Dub1 => "dub1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Fra1 => "fra1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Gru1 => "gru1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Hkg1 => "hkg1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Hnd1 => "hnd1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Iad1 => "iad1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Icn1 => "icn1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Kix1 => "kix1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Lhr1 => "lhr1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Pdx1 => "pdx1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Sfo1 => "sfo1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Sin1 => "sin1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Syd1 => "syd1",
                AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Yul1 => "yul1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion? ToEnum(string value)
        {
            return value switch
            {
                "arn1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Arn1,
                "bom1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Bom1,
                "cdg1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Cdg1,
                "cle1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Cle1,
                "cpt1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Cpt1,
                "dub1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Dub1,
                "fra1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Fra1,
                "gru1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Gru1,
                "hkg1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Hkg1,
                "hnd1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Hnd1,
                "iad1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Iad1,
                "icn1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Icn1,
                "kix1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Kix1,
                "lhr1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Lhr1,
                "pdx1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Pdx1,
                "sfo1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Sfo1,
                "sin1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Sin1,
                "syd1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Syd1,
                "yul1" => AutoSDKSharedf4ec371acca0a7c9SandboxFailoverRegion.Yul1,
                _ => null,
            };
        }
    }
}