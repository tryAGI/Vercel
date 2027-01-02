
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared04a8cb60c180895a
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildCommand")]
        public string? BuildCommand { get; set; }

        /// <summary>
        /// Buildpack runtime slug (e.g. "ruby").
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildpack")]
        public string? Buildpack { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bundle")]
        public bool? Bundle { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bunVersion")]
        public string? BunVersion { get; set; }

        /// <summary>
        /// Set when this build produces the named daemon.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("daemon")]
        public global::Vercel.AutoSDKShared3453ac4a2de2f244? Daemon { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("debug")]
        public bool? Debug { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("devCommand")]
        public string? DevCommand { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("excludeFiles")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>))]
        public global::Vercel.OneOf<string, global::System.Collections.Generic.IList<string>>? ExcludeFiles { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("framework")]
        public string? Framework { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("functions")]
        public global::System.Collections.Generic.Dictionary<string, global::Vercel.AutoSDKShared69f36e3093969a4f>? Functions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("helpers")]
        public bool? Helpers { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("import")]
        public global::System.Collections.Generic.Dictionary<string, string>? Import { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("includeFiles")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>))]
        public global::Vercel.OneOf<string, global::System.Collections.Generic.IList<string>>? IncludeFiles { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("installCommand")]
        public string? InstallCommand { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ldsflags")]
        public string? Ldsflags { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxLambdaSize")]
        public string? MaxLambdaSize { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("middleware")]
        public bool? Middleware { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("middlewareMatcher")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>))]
        public global::Vercel.OneOf<string, global::System.Collections.Generic.IList<string>>? MiddlewareMatcher { get; set; }

        /// <summary>
        /// Enforced runtime for explicitly configured Routing Middleware.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("middlewareRuntime")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared04a8cb60c180895aMiddlewareRuntimeJsonConverter))]
        public global::Vercel.AutoSDKShared04a8cb60c180895aMiddlewareRuntime? MiddlewareRuntime { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nodeVersion")]
        public string? NodeVersion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outputDirectory")]
        public string? OutputDirectory { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectSettings")]
        public global::Vercel.AutoSDKShared04a8cb60c180895aProjectSettings? ProjectSettings { get; set; }

        /// <summary>
        /// When `true`, also pushes Dockerfile images to Vercel Container Registry when the deployment uses Build Output OCI layouts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("publishContainerImages")]
        public bool? PublishContainerImages { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rust")]
        public string? Rust { get; set; }

        /// <summary>
        /// Set when this build serves JavaScript or TypeScript schedules: the `files` its entrypoint names, relative to its root. A file's default export runs its firings, and its `export const config` sets its schedule.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("schedulesEntrypoint")]
        public global::Vercel.AutoSDKShared04a8cb60c180895aSchedulesEntrypoint? SchedulesEntrypoint { get; set; }

        /// <summary>
        /// Set when this build serves a Python schedule's module: the `@schedule` handlers that importing `module` registers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("schedulesModule")]
        public global::Vercel.AutoSDKShared04a8cb60c180895aSchedulesModule? SchedulesModule { get; set; }

        /// <summary>
        /// Owning service name; scopes per-function config such as the v2beta consumer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("serviceName")]
        public string? ServiceName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("zeroConfig")]
        public bool? ZeroConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared04a8cb60c180895a" /> class.
        /// </summary>
        /// <param name="buildCommand"></param>
        /// <param name="buildpack">
        /// Buildpack runtime slug (e.g. "ruby").
        /// </param>
        /// <param name="bundle"></param>
        /// <param name="bunVersion"></param>
        /// <param name="daemon">
        /// Set when this build produces the named daemon.
        /// </param>
        /// <param name="debug"></param>
        /// <param name="devCommand"></param>
        /// <param name="excludeFiles"></param>
        /// <param name="framework"></param>
        /// <param name="functions"></param>
        /// <param name="helpers"></param>
        /// <param name="import"></param>
        /// <param name="includeFiles"></param>
        /// <param name="installCommand"></param>
        /// <param name="ldsflags"></param>
        /// <param name="maxLambdaSize"></param>
        /// <param name="middleware"></param>
        /// <param name="middlewareMatcher"></param>
        /// <param name="middlewareRuntime">
        /// Enforced runtime for explicitly configured Routing Middleware.
        /// </param>
        /// <param name="nodeVersion"></param>
        /// <param name="outputDirectory"></param>
        /// <param name="projectSettings"></param>
        /// <param name="publishContainerImages">
        /// When `true`, also pushes Dockerfile images to Vercel Container Registry when the deployment uses Build Output OCI layouts.
        /// </param>
        /// <param name="rust"></param>
        /// <param name="schedulesEntrypoint">
        /// Set when this build serves JavaScript or TypeScript schedules: the `files` its entrypoint names, relative to its root. A file's default export runs its firings, and its `export const config` sets its schedule.
        /// </param>
        /// <param name="schedulesModule">
        /// Set when this build serves a Python schedule's module: the `@schedule` handlers that importing `module` registers.
        /// </param>
        /// <param name="serviceName">
        /// Owning service name; scopes per-function config such as the v2beta consumer.
        /// </param>
        /// <param name="zeroConfig"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared04a8cb60c180895a(
            string? buildCommand,
            string? buildpack,
            bool? bundle,
            string? bunVersion,
            global::Vercel.AutoSDKShared3453ac4a2de2f244? daemon,
            bool? debug,
            string? devCommand,
            global::Vercel.OneOf<string, global::System.Collections.Generic.IList<string>>? excludeFiles,
            string? framework,
            global::System.Collections.Generic.Dictionary<string, global::Vercel.AutoSDKShared69f36e3093969a4f>? functions,
            bool? helpers,
            global::System.Collections.Generic.Dictionary<string, string>? import,
            global::Vercel.OneOf<string, global::System.Collections.Generic.IList<string>>? includeFiles,
            string? installCommand,
            string? ldsflags,
            string? maxLambdaSize,
            bool? middleware,
            global::Vercel.OneOf<string, global::System.Collections.Generic.IList<string>>? middlewareMatcher,
            global::Vercel.AutoSDKShared04a8cb60c180895aMiddlewareRuntime? middlewareRuntime,
            string? nodeVersion,
            string? outputDirectory,
            global::Vercel.AutoSDKShared04a8cb60c180895aProjectSettings? projectSettings,
            bool? publishContainerImages,
            string? rust,
            global::Vercel.AutoSDKShared04a8cb60c180895aSchedulesEntrypoint? schedulesEntrypoint,
            global::Vercel.AutoSDKShared04a8cb60c180895aSchedulesModule? schedulesModule,
            string? serviceName,
            bool? zeroConfig)
        {
            this.BuildCommand = buildCommand;
            this.Buildpack = buildpack;
            this.Bundle = bundle;
            this.BunVersion = bunVersion;
            this.Daemon = daemon;
            this.Debug = debug;
            this.DevCommand = devCommand;
            this.ExcludeFiles = excludeFiles;
            this.Framework = framework;
            this.Functions = functions;
            this.Helpers = helpers;
            this.Import = import;
            this.IncludeFiles = includeFiles;
            this.InstallCommand = installCommand;
            this.Ldsflags = ldsflags;
            this.MaxLambdaSize = maxLambdaSize;
            this.Middleware = middleware;
            this.MiddlewareMatcher = middlewareMatcher;
            this.MiddlewareRuntime = middlewareRuntime;
            this.NodeVersion = nodeVersion;
            this.OutputDirectory = outputDirectory;
            this.ProjectSettings = projectSettings;
            this.PublishContainerImages = publishContainerImages;
            this.Rust = rust;
            this.SchedulesEntrypoint = schedulesEntrypoint;
            this.SchedulesModule = schedulesModule;
            this.ServiceName = serviceName;
            this.ZeroConfig = zeroConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared04a8cb60c180895a" /> class.
        /// </summary>
        public AutoSDKShared04a8cb60c180895a()
        {
        }

    }
}