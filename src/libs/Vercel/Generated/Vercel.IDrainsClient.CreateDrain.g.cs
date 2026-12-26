#nullable enable

namespace Vercel
{
    public partial interface IDrainsClient
    {
        /// <summary>
        /// Create a new Drain<br/>
        /// Create a new Drain with the provided configuration. Endpoint and header values of a drain connected to a Marketplace store are masked for every caller.
        /// </summary>
        /// <param name="includeSecrets">
        /// Return the endpoint, header values and signing secret of the drain in clear. Needs permission to update drains, and never applies to the values of a drain connected to a Marketplace store.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKShared07d0d14a14feab16> CreateDrainAsync(

            global::Vercel.CreateDrainRequest request,
            bool? includeSecrets = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a new Drain<br/>
        /// Create a new Drain with the provided configuration. Endpoint and header values of a drain connected to a Marketplace store are masked for every caller.
        /// </summary>
        /// <param name="includeSecrets">
        /// Return the endpoint, header values and signing secret of the drain in clear. Needs permission to update drains, and never applies to the values of a drain connected to a Marketplace store.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.AutoSDKShared07d0d14a14feab16>> CreateDrainAsResponseAsync(

            global::Vercel.CreateDrainRequest request,
            bool? includeSecrets = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a new Drain<br/>
        /// Create a new Drain with the provided configuration. Endpoint and header values of a drain connected to a Marketplace store are masked for every caller.
        /// </summary>
        /// <param name="includeSecrets">
        /// Return the endpoint, header values and signing secret of the drain in clear. Needs permission to update drains, and never applies to the values of a drain connected to a Marketplace store.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="name"></param>
        /// <param name="projects"></param>
        /// <param name="projectIds"></param>
        /// <param name="filter"></param>
        /// <param name="schemas"></param>
        /// <param name="delivery"></param>
        /// <param name="sampling"></param>
        /// <param name="transforms"></param>
        /// <param name="source"></param>
        /// <param name="enableAutoPause">
        /// Whether Vercel may pause the drain when most of its deliveries keep failing for 3 days. Defaults to `true`. Failure emails are sent either way.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKShared07d0d14a14feab16> CreateDrainAsync(
            string name,
            global::Vercel.CreateDrainRequestProjects projects,
            global::System.Collections.Generic.Dictionary<string, global::Vercel.CreateDrainRequestSchemas2> schemas,
            bool? includeSecrets = default,
            string? teamId = default,
            string? slug = default,
            global::System.Collections.Generic.IList<string>? projectIds = default,
            global::Vercel.CreateDrainRequestFilter? filter = default,
            global::Vercel.AutoSDKSharedb752ff3299ecdcf8? delivery = default,
            global::System.Collections.Generic.IList<global::Vercel.CreateDrainRequestSamplingItem>? sampling = default,
            global::System.Collections.Generic.IList<global::Vercel.CreateDrainRequestTransform>? transforms = default,
            global::Vercel.OneOf<global::Vercel.OneOf<global::Vercel.CreateDrainRequestSourceVariant1, global::Vercel.CreateDrainRequestSourceVariant2, global::Vercel.CreateDrainRequestSourceVariant3>?, global::Vercel.CreateDrainRequestSource2>? source = default,
            bool? enableAutoPause = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}