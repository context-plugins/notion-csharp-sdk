using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using NotionApi.Core;
using NotionApi.Core.Exceptions;
using NotionApi.Core.Models;
using NotionApi.Core.Request;
using NotionApi.Core.Response;
using NotionApi.Errors;
using NotionApi.Models;
using NotionApi.Requests.Pages;

namespace NotionApi.Api;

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
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Page"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new page that is a child of an existing page or database. If the parent is a database, the property values of the new page must conform to the parent database's schema. The request body must include a parent and properties. Page content can optionally be provided as an array of block objects in the children field.
    /// </remarks>
    public Task<Page> CreatePage(CreatePageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/pages"),
            [],
            [],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Page>(),
            CreatePageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Create a page
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Page"/> of <see cref="CreatePageError"/> instance.</returns>
    /// <remarks>
    /// Creates a new page that is a child of an existing page or database. If the parent is a database, the property values of the new page must conform to the parent database's schema. The request body must include a parent and properties. Page content can optionally be provided as an array of block objects in the children field.
    /// </remarks>
    public Task<ApiResult<Page, CreatePageError>> CreatePageAsResult(CreatePageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/pages"),
            [],
            [],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Page>(),
            CreatePageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Retrieve a page
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Page"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrievePageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a Page object using the ID specified in the path. Returns page properties but not page content (blocks). To retrieve page content, use the retrieve block children endpoint on the page ID.
    /// </remarks>
    public Task<Page> RetrievePage(RetrievePageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/pages/{page_id}"),
            [new TemplateParam("page_id", request.PageId)],
            [new Param("filter_properties", request.FilterProperties)],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Page>(),
            RetrievePageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Retrieve a page
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Page"/> of <see cref="RetrievePageError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a Page object using the ID specified in the path. Returns page properties but not page content (blocks). To retrieve page content, use the retrieve block children endpoint on the page ID.
    /// </remarks>
    public Task<ApiResult<Page, RetrievePageError>> RetrievePageAsResult(RetrievePageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/pages/{page_id}"),
            [new TemplateParam("page_id", request.PageId)],
            [new Param("filter_properties", request.FilterProperties)],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Page>(),
            RetrievePageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Retrieve a page property item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrievePagePropertyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a property item from a page. For paginated properties like rich text, relation, rollup, and people, this endpoint returns a paginated list. For all other property types, it returns a single property item.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> RetrievePageProperty(RetrievePagePropertyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/pages/{page_id}/properties/{property_id}"),
            [new TemplateParam("page_id", request.PageId), new TemplateParam("property_id", request.PropertyId)],
            [new Param("start_cursor", request.StartCursor), new Param("page_size", request.PageSize)],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RetrievePagePropertyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Retrieve a page property item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="RetrievePagePropertyError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a property item from a page. For paginated properties like rich text, relation, rollup, and people, this endpoint returns a paginated list. For all other property types, it returns a single property item.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RetrievePagePropertyError>> RetrievePagePropertyAsResult(RetrievePagePropertyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/pages/{page_id}/properties/{property_id}"),
            [new TemplateParam("page_id", request.PageId), new TemplateParam("property_id", request.PropertyId)],
            [new Param("start_cursor", request.StartCursor), new Param("page_size", request.PageSize)],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RetrievePagePropertyError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Update page properties
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Page"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the properties of a page. Only the properties specified in the request body will be updated. Properties that are not included will remain unchanged. Can also update the page icon, cover, and archived status.
    /// </remarks>
    public Task<Page> UpdatePage(UpdatePageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/pages/{page_id}"),
            [new TemplateParam("page_id", request.PageId)],
            [],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Page>(),
            UpdatePageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Update page properties
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Page"/> of <see cref="UpdatePageError"/> instance.</returns>
    /// <remarks>
    /// Updates the properties of a page. Only the properties specified in the request body will be updated. Properties that are not included will remain unchanged. Can also update the page icon, cover, and archived status.
    /// </remarks>
    public Task<ApiResult<Page, UpdatePageError>> UpdatePageAsResult(UpdatePageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/pages/{page_id}"),
            [new TemplateParam("page_id", request.PageId)],
            [],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Page>(),
            UpdatePageError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
