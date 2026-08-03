using System;
using System.Collections.Generic;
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
/// Pages represent documents in Notion workspaces. They can exist as standalone pages or as entries within a database. Pages contain properties (metadata) and content composed of blocks. Use these endpoints to create, retrieve, update, archive, and manage page properties and content.
/// </summary>
public sealed class Pages
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Pages(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Notion Create a page
    /// </summary>
    /// <param name="body"></param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Page"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreatePageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new page that is a child of an existing page or database. If the parent is a database, the property values of the new page must conform to the parent database's schema. The request body must include a parent and properties. Page content can optionally be provided as an array of block objects in the children field.
    /// </remarks>
    public Task<Page> CreatePage(PagesRequest body,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/pages"),
            [],
            [],
            [new HeaderParam("Notion-Version", notionVersion), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(body),
            JsonResponse.Create<Page>(),
            CreatePageErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);

    /// <summary>
    /// Notion Retrieve a page
    /// </summary>
    /// <param name="pageId">The ID of the page to retrieve.</param>
    /// <param name="filterProperties">A list of page property value IDs to include in the response. If provided, only the specified properties will be returned.</param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Page"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RetrievePageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a Page object using the ID specified in the path. Returns page properties but not page content (blocks). To retrieve page content, use the retrieve block children endpoint on the page ID.
    /// </remarks>
    public Task<Page> RetrievePage(Guid pageId,
        IReadOnlyList<string>? filterProperties,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/pages/{page_id}"),
            [new TemplateParam("page_id", pageId)],
            [new Param("filter_properties", filterProperties)],
            [new HeaderParam("Notion-Version", notionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Page>(),
            RetrievePageErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);

    /// <summary>
    /// Notion Retrieve a page property item
    /// </summary>
    /// <param name="pageId">The ID of the page.</param>
    /// <param name="propertyId">The ID of the property to retrieve.</param>
    /// <param name="startCursor">Pagination cursor for paginated property types. If supplied, returns results starting after the cursor.</param>
    /// <param name="pageSize">Maximum number of property items to return (max 100).</param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="object"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RetrievePagePropertyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a property item from a page. For paginated properties like rich text, relation, rollup, and people, this endpoint returns a paginated list. For all other property types, it returns a single property item.
    /// </remarks>
    public Task<object> RetrievePageProperty(Guid pageId,
        string propertyId,
        string? startCursor,
        int? pageSize,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/pages/{page_id}/properties/{property_id}"),
            [new TemplateParam("page_id", pageId), new TemplateParam("property_id", propertyId)],
            [new Param("start_cursor", startCursor), new Param("page_size", pageSize)],
            [new HeaderParam("Notion-Version", notionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<object>(),
            RetrievePagePropertyErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);

    /// <summary>
    /// Notion Update page properties
    /// </summary>
    /// <param name="pageId">The ID of the page to update.</param>
    /// <param name="body"></param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Page"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="UpdatePageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the properties of a page. Only the properties specified in the request body will be updated. Properties that are not included will remain unchanged. Can also update the page icon, cover, and archived status.
    /// </remarks>
    public Task<Page> UpdatePage(Guid pageId,
        PagesRequest1 body,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/pages/{page_id}"),
            [new TemplateParam("page_id", pageId)],
            [],
            [new HeaderParam("Notion-Version", notionVersion), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(body),
            JsonResponse.Create<Page>(),
            UpdatePageErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);
}
