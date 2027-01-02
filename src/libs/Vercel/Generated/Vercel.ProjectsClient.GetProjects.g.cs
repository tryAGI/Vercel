
#nullable enable

namespace Vercel
{
    public partial class ProjectsClient
    {


        private static readonly global::Vercel.EndPointSecurityRequirement s_GetProjectsSecurityRequirement0 =
            new global::Vercel.EndPointSecurityRequirement
            {
                Authorizations = new global::Vercel.EndPointAuthorizationRequirement[]
                {                    new global::Vercel.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpBearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::Vercel.EndPointSecurityRequirement[] s_GetProjectsSecurityRequirements =
            new global::Vercel.EndPointSecurityRequirement[]
            {                s_GetProjectsSecurityRequirement0,
            };
        partial void PrepareGetProjectsArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string? from,
            ref double? since,
            ref double? until,
            ref global::Vercel.GetProjectsGitForkProtection? gitForkProtection,
            ref string? limit,
            ref string? search,
            ref string? ids,
            ref string? repo,
            ref string? repoId,
            ref string? repoUrl,
            ref string? excludeRepos,
            ref string? edgeConfigId,
            ref string? edgeConfigTokenId,
            ref bool? deprecated,
            ref global::Vercel.GetProjectsElasticConcurrencyEnabled? elasticConcurrencyEnabled,
            ref global::Vercel.GetProjectsStaticIpsEnabled? staticIpsEnabled,
            ref string? buildMachineTypes,
            ref global::Vercel.GetProjectsBuildQueueConfiguration? buildQueueConfiguration,
            ref string? teamId,
            ref string? slug);
        partial void PrepareGetProjectsRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string? from,
            double? since,
            double? until,
            global::Vercel.GetProjectsGitForkProtection? gitForkProtection,
            string? limit,
            string? search,
            string? ids,
            string? repo,
            string? repoId,
            string? repoUrl,
            string? excludeRepos,
            string? edgeConfigId,
            string? edgeConfigTokenId,
            bool? deprecated,
            global::Vercel.GetProjectsElasticConcurrencyEnabled? elasticConcurrencyEnabled,
            global::Vercel.GetProjectsStaticIpsEnabled? staticIpsEnabled,
            string? buildMachineTypes,
            global::Vercel.GetProjectsBuildQueueConfiguration? buildQueueConfiguration,
            string? teamId,
            string? slug);
        partial void ProcessGetProjectsResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessGetProjectsResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Retrieve a list of projects<br/>
        /// Allows to retrieve the list of projects of the authenticated user or team. The list will be paginated and the provided query parameters allow filtering the returned projects.
        /// </summary>
        /// <param name="from">
        /// Query only projects updated after the given timestamp or continuation token.
        /// </param>
        /// <param name="since">
        /// Query only projects updated after this JavaScript timestamp.<br/>
        /// Example: 1540095775941L
        /// </param>
        /// <param name="until">
        /// Query only projects updated before this JavaScript timestamp.<br/>
        /// Example: 1540095775951L
        /// </param>
        /// <param name="gitForkProtection">
        /// Specifies whether PRs from Git forks should require a team member's authorization before it can be deployed<br/>
        /// Example: 1
        /// </param>
        /// <param name="limit">
        /// Limit the number of projects returned
        /// </param>
        /// <param name="search">
        /// Search projects by the name field
        /// </param>
        /// <param name="ids">
        /// Filter results by project IDs. Accepts up to 100 comma-separated IDs. Without `limit`, returns every requested project.<br/>
        /// Example: prj_12HKQaOmR5t5Uy6vdcQsNIiZgHGB,prj_9MhD2FaSaLwCGbSVJvdSjPGcIOsV
        /// </param>
        /// <param name="repo">
        /// Filter results by repo. Also used for project count
        /// </param>
        /// <param name="repoId">
        /// Filter results by Repository ID.
        /// </param>
        /// <param name="repoUrl">
        /// Filter results by Repository URL.<br/>
        /// Example: https://github.com/vercel/next.js
        /// </param>
        /// <param name="excludeRepos">
        /// Filter results by excluding those projects that belong to a repo
        /// </param>
        /// <param name="edgeConfigId">
        /// Filter results by connected Global Config ID
        /// </param>
        /// <param name="edgeConfigTokenId">
        /// Filter results by connected Global Config Token ID
        /// </param>
        /// <param name="deprecated"></param>
        /// <param name="elasticConcurrencyEnabled">
        /// Filter results by projects with elastic concurrency enabled<br/>
        /// Example: 1
        /// </param>
        /// <param name="staticIpsEnabled">
        /// Filter results by projects with Static IPs enabled<br/>
        /// Example: 1
        /// </param>
        /// <param name="buildMachineTypes">
        /// Filter results by effective build machine types. Accepts comma-separated values. Use "elastic" for projects with elastic selection and "default" for projects without a build machine type set.<br/>
        /// Example: default,enhanced
        /// </param>
        /// <param name="buildQueueConfiguration">
        /// Filter results by build queue configuration. SKIP_NAMESPACE_QUEUE includes projects without a configuration set.<br/>
        /// Example: SKIP_NAMESPACE_QUEUE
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
        public async global::System.Threading.Tasks.Task<global::Vercel.OneOf<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared443e1d9f8bda4290>, global::Vercel.GetProjectsResponseVariant2, global::Vercel.GetProjectsResponseVariant3>> GetProjectsAsync(
            string? from = default,
            double? since = default,
            double? until = default,
            global::Vercel.GetProjectsGitForkProtection? gitForkProtection = default,
            string? limit = default,
            string? search = default,
            string? ids = default,
            string? repo = default,
            string? repoId = default,
            string? repoUrl = default,
            string? excludeRepos = default,
            string? edgeConfigId = default,
            string? edgeConfigTokenId = default,
            bool? deprecated = default,
            global::Vercel.GetProjectsElasticConcurrencyEnabled? elasticConcurrencyEnabled = default,
            global::Vercel.GetProjectsStaticIpsEnabled? staticIpsEnabled = default,
            string? buildMachineTypes = default,
            global::Vercel.GetProjectsBuildQueueConfiguration? buildQueueConfiguration = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await GetProjectsAsResponseAsync(
                from: from,
                since: since,
                until: until,
                gitForkProtection: gitForkProtection,
                limit: limit,
                search: search,
                ids: ids,
                repo: repo,
                repoId: repoId,
                repoUrl: repoUrl,
                excludeRepos: excludeRepos,
                edgeConfigId: edgeConfigId,
                edgeConfigTokenId: edgeConfigTokenId,
                deprecated: deprecated,
                elasticConcurrencyEnabled: elasticConcurrencyEnabled,
                staticIpsEnabled: staticIpsEnabled,
                buildMachineTypes: buildMachineTypes,
                buildQueueConfiguration: buildQueueConfiguration,
                teamId: teamId,
                slug: slug,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Retrieve a list of projects<br/>
        /// Allows to retrieve the list of projects of the authenticated user or team. The list will be paginated and the provided query parameters allow filtering the returned projects.
        /// </summary>
        /// <param name="from">
        /// Query only projects updated after the given timestamp or continuation token.
        /// </param>
        /// <param name="since">
        /// Query only projects updated after this JavaScript timestamp.<br/>
        /// Example: 1540095775941L
        /// </param>
        /// <param name="until">
        /// Query only projects updated before this JavaScript timestamp.<br/>
        /// Example: 1540095775951L
        /// </param>
        /// <param name="gitForkProtection">
        /// Specifies whether PRs from Git forks should require a team member's authorization before it can be deployed<br/>
        /// Example: 1
        /// </param>
        /// <param name="limit">
        /// Limit the number of projects returned
        /// </param>
        /// <param name="search">
        /// Search projects by the name field
        /// </param>
        /// <param name="ids">
        /// Filter results by project IDs. Accepts up to 100 comma-separated IDs. Without `limit`, returns every requested project.<br/>
        /// Example: prj_12HKQaOmR5t5Uy6vdcQsNIiZgHGB,prj_9MhD2FaSaLwCGbSVJvdSjPGcIOsV
        /// </param>
        /// <param name="repo">
        /// Filter results by repo. Also used for project count
        /// </param>
        /// <param name="repoId">
        /// Filter results by Repository ID.
        /// </param>
        /// <param name="repoUrl">
        /// Filter results by Repository URL.<br/>
        /// Example: https://github.com/vercel/next.js
        /// </param>
        /// <param name="excludeRepos">
        /// Filter results by excluding those projects that belong to a repo
        /// </param>
        /// <param name="edgeConfigId">
        /// Filter results by connected Global Config ID
        /// </param>
        /// <param name="edgeConfigTokenId">
        /// Filter results by connected Global Config Token ID
        /// </param>
        /// <param name="deprecated"></param>
        /// <param name="elasticConcurrencyEnabled">
        /// Filter results by projects with elastic concurrency enabled<br/>
        /// Example: 1
        /// </param>
        /// <param name="staticIpsEnabled">
        /// Filter results by projects with Static IPs enabled<br/>
        /// Example: 1
        /// </param>
        /// <param name="buildMachineTypes">
        /// Filter results by effective build machine types. Accepts comma-separated values. Use "elastic" for projects with elastic selection and "default" for projects without a build machine type set.<br/>
        /// Example: default,enhanced
        /// </param>
        /// <param name="buildQueueConfiguration">
        /// Filter results by build queue configuration. SKIP_NAMESPACE_QUEUE includes projects without a configuration set.<br/>
        /// Example: SKIP_NAMESPACE_QUEUE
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
        public async global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.OneOf<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared443e1d9f8bda4290>, global::Vercel.GetProjectsResponseVariant2, global::Vercel.GetProjectsResponseVariant3>>> GetProjectsAsResponseAsync(
            string? from = default,
            double? since = default,
            double? until = default,
            global::Vercel.GetProjectsGitForkProtection? gitForkProtection = default,
            string? limit = default,
            string? search = default,
            string? ids = default,
            string? repo = default,
            string? repoId = default,
            string? repoUrl = default,
            string? excludeRepos = default,
            string? edgeConfigId = default,
            string? edgeConfigTokenId = default,
            bool? deprecated = default,
            global::Vercel.GetProjectsElasticConcurrencyEnabled? elasticConcurrencyEnabled = default,
            global::Vercel.GetProjectsStaticIpsEnabled? staticIpsEnabled = default,
            string? buildMachineTypes = default,
            global::Vercel.GetProjectsBuildQueueConfiguration? buildQueueConfiguration = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareGetProjectsArguments(
                httpClient: HttpClient,
                from: ref from,
                since: ref since,
                until: ref until,
                gitForkProtection: ref gitForkProtection,
                limit: ref limit,
                search: ref search,
                ids: ref ids,
                repo: ref repo,
                repoId: ref repoId,
                repoUrl: ref repoUrl,
                excludeRepos: ref excludeRepos,
                edgeConfigId: ref edgeConfigId,
                edgeConfigTokenId: ref edgeConfigTokenId,
                deprecated: ref deprecated,
                elasticConcurrencyEnabled: ref elasticConcurrencyEnabled,
                staticIpsEnabled: ref staticIpsEnabled,
                buildMachineTypes: ref buildMachineTypes,
                buildQueueConfiguration: ref buildQueueConfiguration,
                teamId: ref teamId,
                slug: ref slug);


            var __authorizations = global::Vercel.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_GetProjectsSecurityRequirements,
                operationName: "GetProjectsAsync");

            using var __timeoutCancellationTokenSource = global::Vercel.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::Vercel.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::Vercel.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::Vercel.PathBuilder(
                                path: "/v10/projects",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddOptionalParameter("from", from)
                                .AddOptionalParameter("since", since?.ToString())
                                .AddOptionalParameter("until", until?.ToString())
                                .AddOptionalParameter("gitForkProtection", gitForkProtection?.ToValueString())
                                .AddOptionalParameter("limit", limit)
                                .AddOptionalParameter("search", search)
                                .AddOptionalParameter("ids", ids)
                                .AddOptionalParameter("repo", repo)
                                .AddOptionalParameter("repoId", repoId)
                                .AddOptionalParameter("repoUrl", repoUrl)
                                .AddOptionalParameter("excludeRepos", excludeRepos)
                                .AddOptionalParameter("edgeConfigId", edgeConfigId)
                                .AddOptionalParameter("edgeConfigTokenId", edgeConfigTokenId)
                                .AddOptionalParameter("deprecated", deprecated?.ToString().ToLowerInvariant())
                                .AddOptionalParameter("elasticConcurrencyEnabled", elasticConcurrencyEnabled?.ToValueString())
                                .AddOptionalParameter("staticIpsEnabled", staticIpsEnabled?.ToValueString())
                                .AddOptionalParameter("buildMachineTypes", buildMachineTypes)
                                .AddOptionalParameter("buildQueueConfiguration", buildQueueConfiguration?.ToValueString())
                                .AddOptionalParameter("teamId", teamId)
                                .AddOptionalParameter("slug", slug)
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::Vercel.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Get,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                global::Vercel.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareGetProjectsRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    from: from,
                    since: since,
                    until: until,
                    gitForkProtection: gitForkProtection,
                    limit: limit,
                    search: search,
                    ids: ids,
                    repo: repo,
                    repoId: repoId,
                    repoUrl: repoUrl,
                    excludeRepos: excludeRepos,
                    edgeConfigId: edgeConfigId,
                    edgeConfigTokenId: edgeConfigTokenId,
                    deprecated: deprecated,
                    elasticConcurrencyEnabled: elasticConcurrencyEnabled,
                    staticIpsEnabled: staticIpsEnabled,
                    buildMachineTypes: buildMachineTypes,
                    buildQueueConfiguration: buildQueueConfiguration,
                    teamId: teamId,
                    slug: slug);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::Vercel.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::Vercel.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "GetProjects",
                                methodName: "GetProjectsAsync",
                                pathTemplate: "\"/v10/projects\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::Vercel.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::Vercel.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::Vercel.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Vercel.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "GetProjects",
                                methodName: "GetProjectsAsync",
                                pathTemplate: "\"/v10/projects\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Vercel.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::Vercel.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::Vercel.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::Vercel.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::Vercel.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Vercel.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "GetProjects",
                                methodName: "GetProjectsAsync",
                                pathTemplate: "\"/v10/projects\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Vercel.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessGetProjectsResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Vercel.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Vercel.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "GetProjects",
                                methodName: "GetProjectsAsync",
                                pathTemplate: "\"/v10/projects\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::Vercel.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Vercel.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "GetProjects",
                                methodName: "GetProjectsAsync",
                                pathTemplate: "\"/v10/projects\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            //
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::Vercel.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::Vercel.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_401 is { Length: > 0 } ? __content_401 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_401,
                                    responseBody: __content_401,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::Vercel.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 404)
                            {
                                string? __content_404 = null;
                                global::System.Exception? __exception_404 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_404 = __ex;
                                }


                                throw global::Vercel.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_404 is { Length: > 0 } ? __content_404 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_404,
                                    responseBody: __content_404,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 410)
                            {
                                string? __content_410 = null;
                                global::System.Exception? __exception_410 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_410 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_410 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_410 = __ex;
                                }


                                throw global::Vercel.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_410 is { Length: > 0 } ? __content_410 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_410,
                                    responseBody: __content_410,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessGetProjectsResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Vercel.OneOf<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared443e1d9f8bda4290>, global::Vercel.GetProjectsResponseVariant2, global::Vercel.GetProjectsResponseVariant3>.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Vercel.AutoSDKHttpResponse<global::Vercel.OneOf<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared443e1d9f8bda4290>, global::Vercel.GetProjectsResponseVariant2, global::Vercel.GetProjectsResponseVariant3>>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Vercel.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::Vercel.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::Vercel.OneOf<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared443e1d9f8bda4290>, global::Vercel.GetProjectsResponseVariant2, global::Vercel.GetProjectsResponseVariant3>.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Vercel.AutoSDKHttpResponse<global::Vercel.OneOf<global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared443e1d9f8bda4290>, global::Vercel.GetProjectsResponseVariant2, global::Vercel.GetProjectsResponseVariant3>>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Vercel.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::Vercel.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
    }
}