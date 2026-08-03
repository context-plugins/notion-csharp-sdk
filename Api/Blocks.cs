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
/// Blocks are the fundamental units of content in Notion. Every page is composed of blocks, which can be paragraphs, headings, images, tables, lists, and many other types. Blocks can have children, forming a tree structure. Use these endpoints to retrieve, update, delete blocks and manage block children.
/// </summary>
public sealed class Blocks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Blocks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Notion Append block children
    /// </summary>
    /// <param name="blockId">The ID of the block to append children to. This can be a page ID to add content to a page.</param>
    /// <param name="body"></param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="AppendBlockChildrenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates and appends new children blocks to the parent block specified by block_id. Returns the updated parent block. Blocks can be appended to pages, or to other blocks that support children. The maximum number of blocks that can be appended in a single request is 100.
    /// </remarks>
    public Task<PaginatedList> AppendBlockChildren(Guid blockId,
        BlocksChildrenRequest body,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/blocks/{block_id}/children"),
            [new TemplateParam("block_id", blockId)],
            [],
            [new HeaderParam("Notion-Version", notionVersion), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(body),
            JsonResponse.Create<PaginatedList>(),
            AppendBlockChildrenErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);

    /// <summary>
    /// Notion Delete a block
    /// </summary>
    /// <param name="blockId">The ID of the block to delete (archive).</param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Block"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="DeleteBlockError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets a Block object, including page blocks, to archived: true using the ID specified in the path. This is equivalent to trashing the block in the Notion UI. To restore an archived block, use the update block endpoint to set archived to false.
    /// </remarks>
    public Task<Block> DeleteBlock(Guid blockId,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/blocks/{block_id}"),
            [new TemplateParam("block_id", blockId)],
            [],
            [new HeaderParam("Notion-Version", notionVersion), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<Block>(),
            DeleteBlockErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);

    /// <summary>
    /// Notion Retrieve a block
    /// </summary>
    /// <param name="blockId">The ID of the block to retrieve.</param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Block"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RetrieveBlockError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a Block object using the ID specified in the path. If the block is a page, the page properties will be returned. The block's children are not included; use the retrieve block children endpoint to get them.
    /// </remarks>
    public Task<Block> RetrieveBlock(Guid blockId,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/blocks/{block_id}"),
            [new TemplateParam("block_id", blockId)],
            [],
            [new HeaderParam("Notion-Version", notionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Block>(),
            RetrieveBlockErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);

    /// <summary>
    /// Notion Retrieve block children
    /// </summary>
    /// <param name="blockId">The ID of the block whose children to retrieve. This can be a page ID to retrieve page content.</param>
    /// <param name="startCursor">Pagination cursor to continue fetching results.</param>
    /// <param name="pageSize">Maximum number of blocks to return (max 100).</param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RetrieveBlockChildrenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated array of child block objects contained in the block using the ID specified. This is used to read page content by passing a page ID as the block_id. Responses include a maximum of 100 blocks per request and are returned in the order they appear in the parent block.
    /// </remarks>
    public Task<PaginatedList> RetrieveBlockChildren(Guid blockId,
        string? startCursor,
        int? pageSize,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/blocks/{block_id}/children"),
            [new TemplateParam("block_id", blockId)],
            [new Param("start_cursor", startCursor), new Param("page_size", pageSize)],
            [new HeaderParam("Notion-Version", notionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedList>(),
            RetrieveBlockChildrenErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);

    /// <summary>
    /// Notion Update a block
    /// </summary>
    /// <param name="blockId">The ID of the block to update.</param>
    /// <param name="body"></param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Block"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="UpdateBlockError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the content of a block. The fields that can be updated depend on the block type. Blocks can also be archived by setting the archived field to true.
    /// </remarks>
    public Task<Block> UpdateBlock(Guid blockId,
        BlocksRequest body,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/blocks/{block_id}"),
            [new TemplateParam("block_id", blockId)],
            [],
            [new HeaderParam("Notion-Version", notionVersion), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(body),
            JsonResponse.Create<Block>(),
            UpdateBlockErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);
}
