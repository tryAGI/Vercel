#nullable enable

namespace Vercel
{
    public partial interface IDrainsClient
    {
        /// <summary>
        /// Update an existing Drain<br/>
        /// Update the configuration of an existing drain. Masked values in `delivery` that match what the API returned keep the stored values; other masked values are rejected, and only a drain connected to a Marketplace store can take its delivery from it. Endpoint and header values of a drain connected to a Marketplace store are masked for every caller.
        /// </summary>
        /// <param name="id"></param>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKShared429160bb71564d91> UpdateDrainAsync(
            string id,

            global::Vercel.UpdateDrainRequest request,
            bool? includeSecrets = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an existing Drain<br/>
        /// Update the configuration of an existing drain. Masked values in `delivery` that match what the API returned keep the stored values; other masked values are rejected, and only a drain connected to a Marketplace store can take its delivery from it. Endpoint and header values of a drain connected to a Marketplace store are masked for every caller.
        /// </summary>
        /// <param name="id"></param>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.AutoSDKShared429160bb71564d91>> UpdateDrainAsResponseAsync(
            string id,

            global::Vercel.UpdateDrainRequest request,
            bool? includeSecrets = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an existing Drain<br/>
        /// Update the configuration of an existing drain. Masked values in `delivery` that match what the API returned keep the stored values; other masked values are rejected, and only a drain connected to a Marketplace store can take its delivery from it. Endpoint and header values of a drain connected to a Marketplace store are masked for every caller.
        /// </summary>
        /// <param name="id"></param>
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
        /// <param name="status"></param>
        /// <param name="source"></param>
        /// <param name="enableAutoPause">
        /// Whether Vercel may pause the drain when most of its deliveries keep failing for 3 days. Defaults to `true`. Failure emails are sent either way.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKShared429160bb71564d91> UpdateDrainAsync(
            string id,
            bool? includeSecrets = default,
            string? teamId = default,
            string? slug = default,
            string? name = default,
            global::Vercel.UpdateDrainRequestProjects? projects = default,
            global::System.Collections.Generic.IList<string>? projectIds = default,
            global::Vercel.OneOf<string, global::Vercel.UpdateDrainRequestFilter>? filter = default,
            global::System.Collections.Generic.Dictionary<string, global::Vercel.UpdateDrainRequestSchemas2>? schemas = default,
            global::Vercel.AutoSDKSharedb752ff3299ecdcf8? delivery = default,
            global::System.Collections.Generic.IList<global::Vercel.UpdateDrainRequestSamplingItem>? sampling = default,
            global::System.Collections.Generic.IList<global::Vercel.UpdateDrainRequestTransform>? transforms = default,
            global::Vercel.UpdateDrainRequestStatus? status = default,
            global::Vercel.OneOf<global::Vercel.OneOf<global::Vercel.UpdateDrainRequestSourceVariant1, global::Vercel.UpdateDrainRequestSourceVariant2, global::Vercel.UpdateDrainRequestSourceVariant3>?, global::Vercel.UpdateDrainRequestSource2>? source = default,
            bool? enableAutoPause = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}