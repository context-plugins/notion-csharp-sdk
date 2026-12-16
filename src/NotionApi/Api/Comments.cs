using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using NotionApi.Core;
using NotionApi.Core.Exceptions;
using NotionApi.Core.Models;
using NotionApi.Core.Request;
using NotionApi.Core.Response;
using NotionApi.Errors;
using NotionApi.Models;
using NotionApi.Requests.Comments;

namespace NotionApi.Api;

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
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Comment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCommentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a comment on a page or in an existing discussion thread. The integration must have comment capabilities to use this endpoint.
    /// </remarks>
    public Task<Comment> CreateComment(CreateCommentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/comments"),
            [],
            [],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Comment>(),
            CreateCommentError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Create a comment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Comment"/> of <see cref="CreateCommentError"/> instance.</returns>
    /// <remarks>
    /// Creates a comment on a page or in an existing discussion thread. The integration must have comment capabilities to use this endpoint.
    /// </remarks>
    public Task<ApiResult<Comment, CreateCommentError>> CreateCommentAsResult(CreateCommentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/comments"),
            [],
            [],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Comment>(),
            CreateCommentError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Retrieve comments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCommentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of unresolved comments from a page or block. Requires the integration to have read comment capabilities.
    /// </remarks>
    public Task<PaginatedList> ListComments(ListCommentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/comments"),
            [],
            [
                new Param("block_id", request.BlockId),
                new Param("start_cursor", request.StartCursor),
                new Param("page_size", request.PageSize),
            ],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedList>(),
            ListCommentsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Retrieve comments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedList"/> of <see cref="ListCommentsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of unresolved comments from a page or block. Requires the integration to have read comment capabilities.
    /// </remarks>
    public Task<ApiResult<PaginatedList, ListCommentsError>> ListCommentsAsResult(ListCommentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/comments"),
            [],
            [
                new Param("block_id", request.BlockId),
                new Param("start_cursor", request.StartCursor),
                new Param("page_size", request.PageSize),
            ],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedList>(),
            ListCommentsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
