#nullable enable

namespace Vercel
{
    public partial interface IStorageClient
    {
        /// <summary>
        /// Create a Blob store
        /// </summary>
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
        global::System.Threading.Tasks.Task<global::Vercel.CreateStorageStoresBlobResponse> CreateStorageStoresBlobAsync(

            global::Vercel.CreateStorageStoresBlobRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a Blob store
        /// </summary>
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.CreateStorageStoresBlobResponse>> CreateStorageStoresBlobAsResponseAsync(

            global::Vercel.CreateStorageStoresBlobRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a Blob store
        /// </summary>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="name">
        /// Name of the Blob store. It must be 5 to 70 characters long and unique within the team, ignoring case.
        /// </param>
        /// <param name="region"></param>
        /// <param name="access">
        /// Default Value: public
        /// </param>
        /// <param name="projectId">
        /// ID of a project to connect to the new store in the Production, Preview, and Development environments. This connection adds the Blob environment variables of the store to the project. To see the connection, call `GET /storage/stores/{id}` with the ID of the new store and read `projectsMetadata`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.CreateStorageStoresBlobResponse> CreateStorageStoresBlobAsync(
            string name,
            string? teamId = default,
            string? slug = default,
            global::Vercel.CreateStorageStoresBlobRequestRegion? region = default,
            global::Vercel.CreateStorageStoresBlobRequestAccess? access = default,
            string? projectId = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}