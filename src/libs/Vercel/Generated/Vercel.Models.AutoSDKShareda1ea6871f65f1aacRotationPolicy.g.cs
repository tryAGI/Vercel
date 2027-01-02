
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShareda1ea6871f65f1aacRotationPolicy
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("activationDelayHours")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ActivationDelayHours { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("intervalHours")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double IntervalHours { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextRotationAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string NextRotationAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("revokePreviousAfterHours")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double RevokePreviousAfterHours { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShareda1ea6871f65f1aacRotationPolicy" /> class.
        /// </summary>
        /// <param name="activationDelayHours"></param>
        /// <param name="intervalHours"></param>
        /// <param name="nextRotationAt"></param>
        /// <param name="revokePreviousAfterHours"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShareda1ea6871f65f1aacRotationPolicy(
            double activationDelayHours,
            double intervalHours,
            string nextRotationAt,
            double revokePreviousAfterHours)
        {
            this.ActivationDelayHours = activationDelayHours;
            this.IntervalHours = intervalHours;
            this.NextRotationAt = nextRotationAt ?? throw new global::System.ArgumentNullException(nameof(nextRotationAt));
            this.RevokePreviousAfterHours = revokePreviousAfterHours;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShareda1ea6871f65f1aacRotationPolicy" /> class.
        /// </summary>
        public AutoSDKShareda1ea6871f65f1aacRotationPolicy()
        {
        }

    }
}