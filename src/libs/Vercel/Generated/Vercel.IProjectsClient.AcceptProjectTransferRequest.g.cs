#nullable enable

namespace Vercel
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Accept project transfer request<br/>
        /// Accept a project transfer request initated by another team. &lt;br/&gt; The `code` is generated using the `POST /projects/:idOrName/transfer-request` endpoint. &lt;br/&gt; Because the transfer is asynchronous, poll `GET /v9/projects/{idOrName}` in the destination team until `transferCompletedAt` has a value.
        /// </summary>
        /// <param name="code">
        /// The code of the project transfer request.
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
        global::System.Threading.Tasks.Task<global::Vercel.AcceptProjectTransferRequestResponse> AcceptProjectTransferRequestAsync(
            string code,

            global::Vercel.AcceptProjectTransferRequestRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Accept project transfer request<br/>
        /// Accept a project transfer request initated by another team. &lt;br/&gt; The `code` is generated using the `POST /projects/:idOrName/transfer-request` endpoint. &lt;br/&gt; Because the transfer is asynchronous, poll `GET /v9/projects/{idOrName}` in the destination team until `transferCompletedAt` has a value.
        /// </summary>
        /// <param name="code">
        /// The code of the project transfer request.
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.AcceptProjectTransferRequestResponse>> AcceptProjectTransferRequestAsResponseAsync(
            string code,

            global::Vercel.AcceptProjectTransferRequestRequest request,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Accept project transfer request<br/>
        /// Accept a project transfer request initated by another team. &lt;br/&gt; The `code` is generated using the `POST /projects/:idOrName/transfer-request` endpoint. &lt;br/&gt; Because the transfer is asynchronous, poll `GET /v9/projects/{idOrName}` in the destination team until `transferCompletedAt` has a value.
        /// </summary>
        /// <param name="code">
        /// The code of the project transfer request.
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="newProjectName">
        /// The desired name for the project<br/>
        /// Example: a-project-name
        /// </param>
        /// <param name="paidFeatures"></param>
        /// <param name="acceptedPolicies"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AcceptProjectTransferRequestResponse> AcceptProjectTransferRequestAsync(
            string code,
            string? teamId = default,
            string? slug = default,
            string? newProjectName = default,
            global::Vercel.AcceptProjectTransferRequestRequestPaidFeatures? paidFeatures = default,
            global::System.Collections.Generic.Dictionary<string, global::Vercel.AcceptProjectTransferRequestRequestAcceptedPolicies2>? acceptedPolicies = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}