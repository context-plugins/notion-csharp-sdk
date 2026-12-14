using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using NotionApi.Core;
using NotionApi.Core.Configuration;
using NotionApi.Core.Exceptions;
using NotionApi.Core.Logging;
using NotionApi.Core.Models;
using NotionApi.Core.Request;
using NotionApi.Core.Response;
using NotionApi.Errors;
using NotionApi.Models;
using NotionApi.Requests;

namespace NotionApi;

/// <summary>
/// The Notion API allows developers to integrate with Notion workspaces programmatically. Build integrations that connect Notion with other tools, automate workflows, and manage workspace content including pages, databases, blocks, users, comments, and search. Notion is an all-in-one workspace that combines notes, tasks, wikis, and databases into a flexible, collaborative platform.
/// </summary>
public sealed class NotionApiClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public NotionApiClient(HttpClient httpClient, NotionApiClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "NotionApiClient/2022-06-28 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2022-06-28"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("NOTION_API_LOG"),
            "NotionApiClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    /// <summary>
    /// Notion Append block children
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AppendBlockChildrenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates and appends new children blocks to the parent block specified by block_id. Returns the updated parent block. Blocks can be appended to pages, or to other blocks that support children. The maximum number of blocks that can be appended in a single request is 100.
    /// </remarks>
    public Task<PaginatedList> AppendBlockChildren(AppendBlockChildrenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/blocks/{block_id}/children"),
            [new TemplateParam("block_id", request.BlockId)],
            [],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PaginatedList>(),
            AppendBlockChildrenError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Delete a block
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Block"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteBlockError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets a Block object, including page blocks, to archived: true using the ID specified in the path. This is equivalent to trashing the block in the Notion UI. To restore an archived block, use the update block endpoint to set archived to false.
    /// </remarks>
    public Task<Block> DeleteBlock(DeleteBlockRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/blocks/{block_id}"),
            [new TemplateParam("block_id", request.BlockId)],
            [],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<Block>(),
            DeleteBlockError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Retrieve a block
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Block"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveBlockError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a Block object using the ID specified in the path. If the block is a page, the page properties will be returned. The block's children are not included; use the retrieve block children endpoint to get them.
    /// </remarks>
    public Task<Block> RetrieveBlock(RetrieveBlockRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/blocks/{block_id}"),
            [new TemplateParam("block_id", request.BlockId)],
            [],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Block>(),
            RetrieveBlockError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Retrieve block children
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveBlockChildrenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated array of child block objects contained in the block using the ID specified. This is used to read page content by passing a page ID as the block_id. Responses include a maximum of 100 blocks per request and are returned in the order they appear in the parent block.
    /// </remarks>
    public Task<PaginatedList> RetrieveBlockChildren(RetrieveBlockChildrenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/blocks/{block_id}/children"),
            [new TemplateParam("block_id", request.BlockId)],
            [new Param("start_cursor", request.StartCursor), new Param("page_size", request.PageSize)],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedList>(),
            RetrieveBlockChildrenError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Update a block
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Block"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBlockError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the content of a block. The fields that can be updated depend on the block type. Blocks can also be archived by setting the archived field to true.
    /// </remarks>
    public Task<Block> UpdateBlock(UpdateBlockRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/blocks/{block_id}"),
            [new TemplateParam("block_id", request.BlockId)],
            [],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Block>(),
            UpdateBlockError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
