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
/// Comments allow integrations to read and create comments on pages and blocks within Notion. Comments support rich text content and are associated with discussion threads.
/// </summary>
public sealed class Comments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Comments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Notion Create a comment
    /// </summary>
    /// <param name="body"></param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Comment"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateCommentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a comment on a page or in an existing discussion thread. The integration must have comment capabilities to use this endpoint.
    /// </remarks>
    public Task<Comment> CreateComment(CommentsRequest body,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/comments"),
            [],
            [],
            [new HeaderParam("Notion-Version", notionVersion), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(body),
            JsonResponse.Create<Comment>(),
            CreateCommentErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);

    /// <summary>
    /// Notion Retrieve comments
    /// </summary>
    /// <param name="blockId">The ID of the block or page to retrieve comments for.</param>
    /// <param name="startCursor">Pagination cursor to continue fetching results.</param>
    /// <param name="pageSize">Maximum number of comments to return (max 100).</param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListCommentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of unresolved comments from a page or block. Requires the integration to have read comment capabilities.
    /// </remarks>
    public Task<PaginatedList> ListComments(Guid blockId,
        string? startCursor,
        int? pageSize,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/comments"),
            [],
            [new Param("block_id", blockId),
                new Param("start_cursor", startCursor),
                new Param("page_size", pageSize)],
            [new HeaderParam("Notion-Version", notionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedList>(),
            ListCommentsErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);
}
