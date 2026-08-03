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
/// Databases are collections of Notion pages organized with a shared schema of properties. Each database defines columns (properties) that all its pages share. Databases support filtering, sorting, and querying. Use these endpoints to create, retrieve, update, and query databases.
/// </summary>
public sealed class Databases
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Databases(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Notion Create a database
    /// </summary>
    /// <param name="body"></param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Database"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreateDatabaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a database as a subpage of the specified parent page, with the specified properties schema. A database can be created with a title, properties defining the schema, and an optional description. The parent must be a page that the integration has access to.
    /// </remarks>
    public Task<Database> CreateDatabase(DatabasesRequest body,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/databases"),
            [],
            [],
            [new HeaderParam("Notion-Version", notionVersion), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(body),
            JsonResponse.Create<Database>(),
            CreateDatabaseErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);

    /// <summary>
    /// Notion Query a database
    /// </summary>
    /// <param name="databaseId">The ID of the database to query.</param>
    /// <param name="filterProperties">A list of property IDs to include in the response. Only the specified properties will be returned for each page.</param>
    /// <param name="body"></param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="QueryDatabaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a list of Pages and/or Databases contained in the database, filtered and ordered according to the filter and sort conditions specified in the request body. Responses are paginated and limited to 100 results per request.
    /// </remarks>
    public Task<PaginatedList> QueryDatabase(Guid databaseId,
        IReadOnlyList<string>? filterProperties,
        DatabasesQueryRequest? body,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/databases/{database_id}/query"),
            [new TemplateParam("database_id", databaseId)],
            [new Param("filter_properties", filterProperties)],
            [new HeaderParam("Notion-Version", notionVersion), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(body),
            JsonResponse.Create<PaginatedList>(),
            QueryDatabaseErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);

    /// <summary>
    /// Notion Retrieve a database
    /// </summary>
    /// <param name="databaseId">The ID of the database to retrieve.</param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Database"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RetrieveDatabaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a Database object using the ID specified in the path. Returns the database properties schema and metadata.
    /// </remarks>
    public Task<Database> RetrieveDatabase(Guid databaseId,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/databases/{database_id}"),
            [new TemplateParam("database_id", databaseId)],
            [],
            [new HeaderParam("Notion-Version", notionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Database>(),
            RetrieveDatabaseErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);

    /// <summary>
    /// Notion Update a database
    /// </summary>
    /// <param name="databaseId">The ID of the database to update.</param>
    /// <param name="body"></param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Database"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="UpdateDatabaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing database's title, description, or properties schema. Only the fields specified in the request body will be updated. To remove a property from the schema, set its value to null.
    /// </remarks>
    public Task<Database> UpdateDatabase(Guid databaseId,
        DatabasesRequest1 body,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/databases/{database_id}"),
            [new TemplateParam("database_id", databaseId)],
            [],
            [new HeaderParam("Notion-Version", notionVersion), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(body),
            JsonResponse.Create<Database>(),
            UpdateDatabaseErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);
}
