
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion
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
    public static class AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion value)
        {
            return value switch
            {
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Arn1 => "arn1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Bom1 => "bom1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Cdg1 => "cdg1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Cle1 => "cle1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Cpt1 => "cpt1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Dub1 => "dub1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Fra1 => "fra1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Gru1 => "gru1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Hkg1 => "hkg1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Hnd1 => "hnd1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Iad1 => "iad1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Icn1 => "icn1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Kix1 => "kix1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Lhr1 => "lhr1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Pdx1 => "pdx1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Sfo1 => "sfo1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Sin1 => "sin1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Syd1 => "syd1",
                AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Yul1 => "yul1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion? ToEnum(string value)
        {
            return value switch
            {
                "arn1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Arn1,
                "bom1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Bom1,
                "cdg1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Cdg1,
                "cle1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Cle1,
                "cpt1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Cpt1,
                "dub1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Dub1,
                "fra1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Fra1,
                "gru1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Gru1,
                "hkg1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Hkg1,
                "hnd1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Hnd1,
                "iad1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Iad1,
                "icn1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Icn1,
                "kix1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Kix1,
                "lhr1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Lhr1,
                "pdx1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Pdx1,
                "sfo1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Sfo1,
                "sin1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Sin1,
                "syd1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Syd1,
                "yul1" => AutoSDKSharedd7f67a0f833193eaSandboxFailoverRegion.Yul1,
                _ => null,
            };
        }
    }
}