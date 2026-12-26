
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetProjectBoxesResponseDaemonConfig
    {
        /// <summary>
        /// Target CPU architecture. Defaults to amd64.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("architecture")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetProjectBoxesResponseDaemonConfigArchitectureJsonConverter))]
        public global::Vercel.GetProjectBoxesResponseDaemonConfigArchitecture? Architecture { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("command")]
        public global::System.Collections.Generic.IList<string>? Command { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("configuredInstances")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<double?, global::System.Collections.Generic.Dictionary<string, double>>))]
        public global::Vercel.OneOf<double?, global::System.Collections.Generic.Dictionary<string, double>>? ConfiguredInstances { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetProjectBoxesResponseDaemonConfigImage Image { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instances")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<double?, global::System.Collections.Generic.Dictionary<string, double>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.OneOf<double?, global::System.Collections.Generic.Dictionary<string, double>> Instances { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("livenessProbe")]
        public global::Vercel.GetProjectBoxesResponseDaemonConfigLivenessProbe? LivenessProbe { get; set; }

        /// <summary>
        /// ID of the perimeter the daemon runs in. Absent when it runs in none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("perimeter")]
        public string? Perimeter { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resources")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetProjectBoxesResponseDaemonConfigResources Resources { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("terminationGracePeriodSeconds")]
        public double? TerminationGracePeriodSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetProjectBoxesResponseDaemonConfig" /> class.
        /// </summary>
        /// <param name="image"></param>
        /// <param name="instances"></param>
        /// <param name="resources"></param>
        /// <param name="architecture">
        /// Target CPU architecture. Defaults to amd64.
        /// </param>
        /// <param name="command"></param>
        /// <param name="configuredInstances"></param>
        /// <param name="livenessProbe"></param>
        /// <param name="perimeter">
        /// ID of the perimeter the daemon runs in. Absent when it runs in none.
        /// </param>
        /// <param name="terminationGracePeriodSeconds"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetProjectBoxesResponseDaemonConfig(
            global::Vercel.GetProjectBoxesResponseDaemonConfigImage image,
            global::Vercel.OneOf<double?, global::System.Collections.Generic.Dictionary<string, double>> instances,
            global::Vercel.GetProjectBoxesResponseDaemonConfigResources resources,
            global::Vercel.GetProjectBoxesResponseDaemonConfigArchitecture? architecture,
            global::System.Collections.Generic.IList<string>? command,
            global::Vercel.OneOf<double?, global::System.Collections.Generic.Dictionary<string, double>>? configuredInstances,
            global::Vercel.GetProjectBoxesResponseDaemonConfigLivenessProbe? livenessProbe,
            string? perimeter,
            double? terminationGracePeriodSeconds)
        {
            this.Architecture = architecture;
            this.Command = command;
            this.ConfiguredInstances = configuredInstances;
            this.Image = image ?? throw new global::System.ArgumentNullException(nameof(image));
            this.Instances = instances;
            this.LivenessProbe = livenessProbe;
            this.Perimeter = perimeter;
            this.Resources = resources ?? throw new global::System.ArgumentNullException(nameof(resources));
            this.TerminationGracePeriodSeconds = terminationGracePeriodSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetProjectBoxesResponseDaemonConfig" /> class.
        /// </summary>
        public GetProjectBoxesResponseDaemonConfig()
        {
        }

    }
}