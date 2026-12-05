#nullable enable

namespace Vercel
{
    public partial interface IStorageClient
    {
        /// <summary>
        /// Create a Blob store
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.CreateStorageStoresBlobResponse> CreateStorageStoresBlobAsync(

            global::Vercel.CreateStorageStoresBlobRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a Blob store
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.CreateStorageStoresBlobResponse>> CreateStorageStoresBlobAsResponseAsync(

            global::Vercel.CreateStorageStoresBlobRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a Blob store
        /// </summary>
        /// <param name="name"></param>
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
            global::Vercel.CreateStorageStoresBlobRequestRegion? region = default,
            global::Vercel.CreateStorageStoresBlobRequestAccess? access = default,
            string? projectId = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}