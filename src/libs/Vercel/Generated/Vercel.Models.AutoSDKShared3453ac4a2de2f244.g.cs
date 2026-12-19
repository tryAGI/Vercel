
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Set when this build produces the named daemon.
    /// </summary>
    public sealed partial class AutoSDKShared3453ac4a2de2f244
    {
        /// <summary>
        /// Bindings to services in the same deployment.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bindings")]
        public global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared3453ac4a2de2f244Binding>? Bindings { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("command")]
        public global::System.Collections.Generic.IList<string>? Command { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entrypoint")]
        public string? Entrypoint { get; set; }

        /// <summary>
        /// Prebuilt Vercel Container Registry image to run instead of building one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image")]
        public string? Image { get; set; }

        /// <summary>
        /// Instance counts by region.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instances")]
        public global::System.Collections.Generic.Dictionary<string, double>? Instances { get; set; }

        /// <summary>
        /// A Kubernetes-style HTTP liveness probe.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("livenessProbe")]
        public global::Vercel.AutoSDKShared3453ac4a2de2f244LivenessProbe? LivenessProbe { get; set; }

        /// <summary>
        /// ID of the perimeter (`pmtr_...`) the daemon runs inside.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("perimeter")]
        public string? Perimeter { get; set; }

        /// <summary>
        /// Instance counts by region.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("replicas")]
        public global::System.Collections.Generic.Dictionary<string, double>? Replicas { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resources")]
        public global::Vercel.AutoSDKShared3453ac4a2de2f244Resources? Resources { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("root")]
        public string? Root { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("terminationGracePeriodSeconds")]
        public double? TerminationGracePeriodSeconds { get; set; }

        /// <summary>
        /// Dockerfile stage from an `entrypoint` like `Dockerfile#worker`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildTarget")]
        public string? BuildTarget { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared3453ac4a2de2f244" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="bindings">
        /// Bindings to services in the same deployment.
        /// </param>
        /// <param name="command"></param>
        /// <param name="entrypoint"></param>
        /// <param name="image">
        /// Prebuilt Vercel Container Registry image to run instead of building one.
        /// </param>
        /// <param name="instances">
        /// Instance counts by region.
        /// </param>
        /// <param name="livenessProbe">
        /// A Kubernetes-style HTTP liveness probe.
        /// </param>
        /// <param name="perimeter">
        /// ID of the perimeter (`pmtr_...`) the daemon runs inside.
        /// </param>
        /// <param name="replicas">
        /// Instance counts by region.
        /// </param>
        /// <param name="resources"></param>
        /// <param name="root"></param>
        /// <param name="terminationGracePeriodSeconds"></param>
        /// <param name="buildTarget">
        /// Dockerfile stage from an `entrypoint` like `Dockerfile#worker`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared3453ac4a2de2f244(
            string name,
            global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared3453ac4a2de2f244Binding>? bindings,
            global::System.Collections.Generic.IList<string>? command,
            string? entrypoint,
            string? image,
            global::System.Collections.Generic.Dictionary<string, double>? instances,
            global::Vercel.AutoSDKShared3453ac4a2de2f244LivenessProbe? livenessProbe,
            string? perimeter,
            global::System.Collections.Generic.Dictionary<string, double>? replicas,
            global::Vercel.AutoSDKShared3453ac4a2de2f244Resources? resources,
            string? root,
            double? terminationGracePeriodSeconds,
            string? buildTarget)
        {
            this.Bindings = bindings;
            this.Command = command;
            this.Entrypoint = entrypoint;
            this.Image = image;
            this.Instances = instances;
            this.LivenessProbe = livenessProbe;
            this.Perimeter = perimeter;
            this.Replicas = replicas;
            this.Resources = resources;
            this.Root = root;
            this.TerminationGracePeriodSeconds = terminationGracePeriodSeconds;
            this.BuildTarget = buildTarget;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared3453ac4a2de2f244" /> class.
        /// </summary>
        public AutoSDKShared3453ac4a2de2f244()
        {
        }

    }
}