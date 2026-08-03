using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Notion.Core;
using Notion.Core.Exceptions;
using Notion.Core.Models;
using Notion.Core.Request;
using Notion.Core.Response;
using Notion.Errors;
using Notion.Models;

namespace Notion.Api;

/// <summary>
/// Search allows querying across all pages and databases that the integration has access to. Results can be filtered by object type and sorted by relevance or last edited time.
/// </summary>
public sealed class Search
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Search(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Notion Search by title
    /// </summary>
    /// <param name="body"></param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="SearchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches all parent or child pages and databases that have been shared with an integration. Returns results based on the query, filter, and sort parameters. Results are sorted by relevance by default but can be sorted by last_edited_time. The search indexing may not be immediate, so recently created or updated objects may not appear right away.
    /// </remarks>
    public Task<PaginatedList> SearchInvoke(SearchRequest? body,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/search"),
            [],
            [],
            [new HeaderParam("Notion-Version", notionVersion), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(body),
            JsonResponse.Create<PaginatedList>(),
            SearchErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);
}
