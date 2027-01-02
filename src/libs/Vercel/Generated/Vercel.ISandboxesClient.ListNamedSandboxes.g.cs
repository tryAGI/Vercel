#nullable enable

namespace Vercel
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// List sandboxes<br/>
        /// Retrieves a paginated list of named sandboxes belonging to a specific project. Results can be sorted by creation time or name, and optionally filtered by name prefix or status. Overdue sessions for running and stopping sandboxes are recovered before returning the page, so an entry may no longer match its queried status after recovery.
        /// </summary>
        /// <param name="project">
        /// The unique identifier or name of the project to list named sandboxes for. Required unless using a Vercel OIDC token scoped to a project.<br/>
        /// Example: prj_abc123
        /// </param>
        /// <param name="limit">
        /// Maximum number of named sandboxes to return in the response. Used for pagination.<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="sortBy">
        /// Field to sort by.<br/>
        /// Default Value: createdAt
        /// </param>
        /// <param name="namePrefix">
        /// Filter named sandboxes whose name starts with this prefix. Only valid when sortBy=name.
        /// </param>
        /// <param name="cursor">
        /// Opaque pagination cursor from a previous response.
        /// </param>
        /// <param name="sortOrder">
        /// Sort direction. Defaults to desc.<br/>
        /// Default Value: desc
        /// </param>
        /// <param name="status">
        /// Filter named sandboxes by status. Only valid when sortBy is createdAt.
        /// </param>
        /// <param name="tags">
        /// Filter sandboxes by tag. Format: "key:value". Only one tag filter is supported at a time.
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.ListNamedSandboxesResponse> ListNamedSandboxesAsync(
            string? project = default,
            double? limit = default,
            global::Vercel.ListNamedSandboxesSortBy? sortBy = default,
            string? namePrefix = default,
            string? cursor = default,
            global::Vercel.ListNamedSandboxesSortOrder? sortOrder = default,
            global::Vercel.ListNamedSandboxesStatus? status = default,
            global::Vercel.AnyOf<string, global::System.Collections.Generic.IList<string>>? tags = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List sandboxes<br/>
        /// Retrieves a paginated list of named sandboxes belonging to a specific project. Results can be sorted by creation time or name, and optionally filtered by name prefix or status. Overdue sessions for running and stopping sandboxes are recovered before returning the page, so an entry may no longer match its queried status after recovery.
        /// </summary>
        /// <param name="project">
        /// The unique identifier or name of the project to list named sandboxes for. Required unless using a Vercel OIDC token scoped to a project.<br/>
        /// Example: prj_abc123
        /// </param>
        /// <param name="limit">
        /// Maximum number of named sandboxes to return in the response. Used for pagination.<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="sortBy">
        /// Field to sort by.<br/>
        /// Default Value: createdAt
        /// </param>
        /// <param name="namePrefix">
        /// Filter named sandboxes whose name starts with this prefix. Only valid when sortBy=name.
        /// </param>
        /// <param name="cursor">
        /// Opaque pagination cursor from a previous response.
        /// </param>
        /// <param name="sortOrder">
        /// Sort direction. Defaults to desc.<br/>
        /// Default Value: desc
        /// </param>
        /// <param name="status">
        /// Filter named sandboxes by status. Only valid when sortBy is createdAt.
        /// </param>
        /// <param name="tags">
        /// Filter sandboxes by tag. Format: "key:value". Only one tag filter is supported at a time.
        /// </param>
        /// <param name="teamId">
        /// Example: team_1a2b3c4d5e6f7g8h9i0j1k2l
        /// </param>
        /// <param name="slug">
        /// Example: my-team-url-slug
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.ListNamedSandboxesResponse>> ListNamedSandboxesAsResponseAsync(
            string? project = default,
            double? limit = default,
            global::Vercel.ListNamedSandboxesSortBy? sortBy = default,
            string? namePrefix = default,
            string? cursor = default,
            global::Vercel.ListNamedSandboxesSortOrder? sortOrder = default,
            global::Vercel.ListNamedSandboxesStatus? status = default,
            global::Vercel.AnyOf<string, global::System.Collections.Generic.IList<string>>? tags = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}