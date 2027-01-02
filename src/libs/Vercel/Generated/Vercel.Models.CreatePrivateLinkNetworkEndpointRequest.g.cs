
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreatePrivateLinkNetworkEndpointRequest
    {
        /// <summary>
        /// The name of the PrivateLink endpoint, used as its label in the Vercel dashboard.<br/>
        /// Example: payments-db
        /// </summary>
        /// <example>payments-db</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The name of the AWS VPC endpoint service to connect to. When its AWS region differs from the network region, the service must allow cross-region access.<br/>
        /// Example: com.amazonaws.vpce.us-east-1.vpce-svc-0123456789abcdef0
        /// </summary>
        /// <example>com.amazonaws.vpce.us-east-1.vpce-svc-0123456789abcdef0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("awsServiceName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AwsServiceName { get; set; }

        /// <summary>
        /// Whether to resolve the endpoint service through its private DNS names once the endpoint is available. Defaults to `false`.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enablePrivateDns")]
        public bool? EnablePrivateDns { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePrivateLinkNetworkEndpointRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// The name of the PrivateLink endpoint, used as its label in the Vercel dashboard.<br/>
        /// Example: payments-db
        /// </param>
        /// <param name="awsServiceName">
        /// The name of the AWS VPC endpoint service to connect to. When its AWS region differs from the network region, the service must allow cross-region access.<br/>
        /// Example: com.amazonaws.vpce.us-east-1.vpce-svc-0123456789abcdef0
        /// </param>
        /// <param name="enablePrivateDns">
        /// Whether to resolve the endpoint service through its private DNS names once the endpoint is available. Defaults to `false`.<br/>
        /// Example: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreatePrivateLinkNetworkEndpointRequest(
            string name,
            string awsServiceName,
            bool? enablePrivateDns)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.AwsServiceName = awsServiceName ?? throw new global::System.ArgumentNullException(nameof(awsServiceName));
            this.EnablePrivateDns = enablePrivateDns;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePrivateLinkNetworkEndpointRequest" /> class.
        /// </summary>
        public CreatePrivateLinkNetworkEndpointRequest()
        {
        }

    }
}