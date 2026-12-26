#nullable enable

namespace Vercel
{
    public partial interface ILogsClient
    {
        /// <summary>
        /// Get logs for a deployment<br/>
        /// Streams live runtime logs for a deployment as newline-delimited JSON. The first poll looks back 10 seconds from when polling starts. The response headers arrive after the first successful poll, even if it returns no logs. Parse each line as a separate JSON object and close the connection when you stop watching. The server ends the stream after about five minutes or when it reaches your plan's line limit. A final line can indicate a limit with `source: "delimiter"` and `level: "error"`. For a bounded JSON response, call `POST /v1/observability/events` with `event: "vercel.log"` and a time range. This event reads historical runtime logs and requires permission to list logs for the requested projects.
        /// </summary>
        /// <param name="projectId">
        /// The ID or name of the project containing the deployment.
        /// </param>
        /// <param name="deploymentId">
        /// The ID or hostname of the deployment.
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
        global::System.Threading.Tasks.Task<global::Vercel.GetRuntimeLogsResponse> GetRuntimeLogsAsync(
            string projectId,
            string deploymentId,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get logs for a deployment<br/>
        /// Streams live runtime logs for a deployment as newline-delimited JSON. The first poll looks back 10 seconds from when polling starts. The response headers arrive after the first successful poll, even if it returns no logs. Parse each line as a separate JSON object and close the connection when you stop watching. The server ends the stream after about five minutes or when it reaches your plan's line limit. A final line can indicate a limit with `source: "delimiter"` and `level: "error"`. For a bounded JSON response, call `POST /v1/observability/events` with `event: "vercel.log"` and a time range. This event reads historical runtime logs and requires permission to list logs for the requested projects.
        /// </summary>
        /// <param name="projectId">
        /// The ID or name of the project containing the deployment.
        /// </param>
        /// <param name="deploymentId">
        /// The ID or hostname of the deployment.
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
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.GetRuntimeLogsResponse>> GetRuntimeLogsAsResponseAsync(
            string projectId,
            string deploymentId,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}