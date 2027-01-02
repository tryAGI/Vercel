#nullable enable

namespace Vercel
{
    public partial interface IGlobalConfigClient
    {
        /// <summary>
        /// Update Global Config items in batch<br/>
        /// Update multiple Global Config items in a single request. Use `If-Match` to avoid overwriting changes made since your read. The response includes the digest for the resulting items, even if the update changed nothing. The digest covers item keys and values. Description changes leave it unchanged. Empty batches require permission to read the Global Config.
        /// </summary>
        /// <param name="ifMatch">
        /// A single store digest in double quotes. Get the `digest` from `GET /v1/global-config/{edgeConfigId}` before reading the items you plan to change. If your changes build on a previous PATCH, use the `digest` from that response. The item list's `ETag` is a cache validator. Omit `If-Match` for an unconditional update.
        /// </param>
        /// <param name="edgeConfigId"></param>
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
        global::System.Threading.Tasks.Task<global::Vercel.PatchEdgeConfigItemsResponse> PatchEdgeConfigItemsAsync(
            string edgeConfigId,

            global::Vercel.PatchEdgeConfigItemsRequest request,
            string? ifMatch = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Global Config items in batch<br/>
        /// Update multiple Global Config items in a single request. Use `If-Match` to avoid overwriting changes made since your read. The response includes the digest for the resulting items, even if the update changed nothing. The digest covers item keys and values. Description changes leave it unchanged. Empty batches require permission to read the Global Config.
        /// </summary>
        /// <param name="ifMatch">
        /// A single store digest in double quotes. Get the `digest` from `GET /v1/global-config/{edgeConfigId}` before reading the items you plan to change. If your changes build on a previous PATCH, use the `digest` from that response. The item list's `ETag` is a cache validator. Omit `If-Match` for an unconditional update.
        /// </param>
        /// <param name="edgeConfigId"></param>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.PatchEdgeConfigItemsResponse>> PatchEdgeConfigItemsAsResponseAsync(
            string edgeConfigId,

            global::Vercel.PatchEdgeConfigItemsRequest request,
            string? ifMatch = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Global Config items in batch<br/>
        /// Update multiple Global Config items in a single request. Use `If-Match` to avoid overwriting changes made since your read. The response includes the digest for the resulting items, even if the update changed nothing. The digest covers item keys and values. Description changes leave it unchanged. Empty batches require permission to read the Global Config.
        /// </summary>
        /// <param name="ifMatch">
        /// A single store digest in double quotes. Get the `digest` from `GET /v1/global-config/{edgeConfigId}` before reading the items you plan to change. If your changes build on a previous PATCH, use the `digest` from that response. The item list's `ETag` is a cache validator. Omit `If-Match` for an unconditional update.
        /// </param>
        /// <param name="edgeConfigId"></param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="items"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.PatchEdgeConfigItemsResponse> PatchEdgeConfigItemsAsync(
            string edgeConfigId,
            global::System.Collections.Generic.IList<global::Vercel.PatchEdgeConfigItemsRequestItem> items,
            string? ifMatch = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}