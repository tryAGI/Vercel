
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutTeamFirewallConfigRequestCrs
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sd")]
        public global::Vercel.PutTeamFirewallConfigRequestCrsSd? Sd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ma")]
        public global::Vercel.PutTeamFirewallConfigRequestCrsMa? Ma { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lfi")]
        public global::Vercel.PutTeamFirewallConfigRequestCrsLfi? Lfi { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rfi")]
        public global::Vercel.PutTeamFirewallConfigRequestCrsRfi? Rfi { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rce")]
        public global::Vercel.PutTeamFirewallConfigRequestCrsRce? Rce { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("php")]
        public global::Vercel.PutTeamFirewallConfigRequestCrsPhp? Php { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gen")]
        public global::Vercel.PutTeamFirewallConfigRequestCrsGen? Gen { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("xss")]
        public global::Vercel.PutTeamFirewallConfigRequestCrsXss? Xss { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sqli")]
        public global::Vercel.PutTeamFirewallConfigRequestCrsSqli? Sqli { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sf")]
        public global::Vercel.PutTeamFirewallConfigRequestCrsSf? Sf { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("java")]
        public global::Vercel.PutTeamFirewallConfigRequestCrsJava? Java { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutTeamFirewallConfigRequestCrs" /> class.
        /// </summary>
        /// <param name="sd"></param>
        /// <param name="ma"></param>
        /// <param name="lfi"></param>
        /// <param name="rfi"></param>
        /// <param name="rce"></param>
        /// <param name="php"></param>
        /// <param name="gen"></param>
        /// <param name="xss"></param>
        /// <param name="sqli"></param>
        /// <param name="sf"></param>
        /// <param name="java"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutTeamFirewallConfigRequestCrs(
            global::Vercel.PutTeamFirewallConfigRequestCrsSd? sd,
            global::Vercel.PutTeamFirewallConfigRequestCrsMa? ma,
            global::Vercel.PutTeamFirewallConfigRequestCrsLfi? lfi,
            global::Vercel.PutTeamFirewallConfigRequestCrsRfi? rfi,
            global::Vercel.PutTeamFirewallConfigRequestCrsRce? rce,
            global::Vercel.PutTeamFirewallConfigRequestCrsPhp? php,
            global::Vercel.PutTeamFirewallConfigRequestCrsGen? gen,
            global::Vercel.PutTeamFirewallConfigRequestCrsXss? xss,
            global::Vercel.PutTeamFirewallConfigRequestCrsSqli? sqli,
            global::Vercel.PutTeamFirewallConfigRequestCrsSf? sf,
            global::Vercel.PutTeamFirewallConfigRequestCrsJava? java)
        {
            this.Sd = sd;
            this.Ma = ma;
            this.Lfi = lfi;
            this.Rfi = rfi;
            this.Rce = rce;
            this.Php = php;
            this.Gen = gen;
            this.Xss = xss;
            this.Sqli = sqli;
            this.Sf = sf;
            this.Java = java;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutTeamFirewallConfigRequestCrs" /> class.
        /// </summary>
        public PutTeamFirewallConfigRequestCrs()
        {
        }

    }
}