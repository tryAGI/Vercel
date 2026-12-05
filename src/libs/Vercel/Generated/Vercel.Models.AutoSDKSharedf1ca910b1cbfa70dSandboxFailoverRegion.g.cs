
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion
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
    public static class AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion value)
        {
            return value switch
            {
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Arn1 => "arn1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Bom1 => "bom1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Cdg1 => "cdg1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Cle1 => "cle1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Cpt1 => "cpt1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Dub1 => "dub1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Fra1 => "fra1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Gru1 => "gru1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Hkg1 => "hkg1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Hnd1 => "hnd1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Iad1 => "iad1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Icn1 => "icn1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Kix1 => "kix1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Lhr1 => "lhr1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Pdx1 => "pdx1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Sfo1 => "sfo1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Sin1 => "sin1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Syd1 => "syd1",
                AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Yul1 => "yul1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion? ToEnum(string value)
        {
            return value switch
            {
                "arn1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Arn1,
                "bom1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Bom1,
                "cdg1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Cdg1,
                "cle1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Cle1,
                "cpt1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Cpt1,
                "dub1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Dub1,
                "fra1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Fra1,
                "gru1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Gru1,
                "hkg1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Hkg1,
                "hnd1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Hnd1,
                "iad1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Iad1,
                "icn1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Icn1,
                "kix1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Kix1,
                "lhr1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Lhr1,
                "pdx1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Pdx1,
                "sfo1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Sfo1,
                "sin1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Sin1,
                "syd1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Syd1,
                "yul1" => AutoSDKSharedf1ca910b1cbfa70dSandboxFailoverRegion.Yul1,
                _ => null,
            };
        }
    }
}