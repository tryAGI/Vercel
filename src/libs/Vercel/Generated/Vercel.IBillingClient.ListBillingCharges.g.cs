#nullable enable

namespace Vercel
{
    public partial interface IBillingClient
    {
        /// <summary>
        /// List FOCUS billing charges<br/>
        /// Returns the billing charge data in FOCUS v1.3 JSONL format for a specified Vercel team, within a date range specified by `from` and `to` query parameters. Supports 1-day granularity with a maximum date range of 1 year. Each charge covers one day starting at midnight in America/Los_Angeles, so `ChargePeriodStart` is 08:00 UTC in winter and 07:00 UTC in summer. The response is streamed as newline-delimited JSON (JSONL) and can be optionally compressed with gzip if the `Accept-Encoding: gzip` header is provided. Returns 200 with an empty body if a paid team or organization has no recorded charges in the requested range. If you expected charges, check the team (`teamId` or `slug`) or organization (`orgId`) you selected. `SkuId` is the stable product ID. For unmapped items, it is derived from the item identifier. Days with no cost and no usage for a product are omitted. `ServiceCategory` is the closest FOCUS service category, and `x_ServiceCategory` is the Vercel product category. `BillingAccountId` and `BillingAccountName` are the account that is invoiced: the organization for a team in an organization with Enterprise teams, otherwise the team. `SubAccountId` and `SubAccountName` are the team. With `orgId` instead of a team, returns a row per team and product in an organization with Enterprise teams, plus Organization (unallocated) rows for spend no single team used; this requires the OrgAdmin or OrgViewer role. A team in such an organization, including the one that holds its subscription, gets only its own rows. Those rows are not split by region or project, and `x_CostAttribution` marks how cost was split between teams. This is only available for Owner, Member, Developer, Security, Billing, and Enterprise Viewer roles for the supplied team. Requests are rate limited per team; the `X-RateLimit-Limit`, `X-RateLimit-Remaining`, and `X-RateLimit-Reset` response headers report the current limit. Returns a 503 with a `Retry-After` header, in seconds, when billing data is temporarily unavailable. The error code is `billing_data_rate_limited` when the billing provider is rate limiting requests and `billing_data_unavailable` when it is unreachable or failing. Retry after the given delay.
        /// </summary>
        /// <param name="from">
        /// Inclusive start of the date range as an ISO 8601 date-time string in UTC.<br/>
        /// Example: 2025-01-01T00:00:00.000Z
        /// </param>
        /// <param name="to">
        /// Exclusive end of the date range as an ISO 8601 date-time string in UTC.<br/>
        /// Example: 2025-01-31T00:00:00.000Z
        /// </param>
        /// <param name="orgId">
        /// The Organization identifier. Returns charges for every team in the organization, split by team, instead of a single team. Cannot be combined with `teamId` or `slug`. Requires the OrgAdmin or OrgViewer role.<br/>
        /// Example: org_123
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
        /// <remarks>
        /// curl -N --request GET \<br/>
        ///   --url 'https://api.vercel.com/v1/billing/charges?teamId=&lt;team&gt;&amp;from=&lt;from_date&gt;&amp;to=&lt;to_date&gt;' \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Accept-Encoding: gzip' \<br/>
        ///   --compressed
        /// </remarks>
        global::System.Collections.Generic.IAsyncEnumerable<global::Vercel.ListBillingChargesResponse> ListBillingChargesAsync(
            string from,
            string to,
            string? orgId = default,
            string? teamId = default,
            string? slug = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}