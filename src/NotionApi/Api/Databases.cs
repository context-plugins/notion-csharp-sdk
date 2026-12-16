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
using NotionApi.Requests.Databases;

namespace NotionApi.Api;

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
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Database"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDatabaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a database as a subpage of the specified parent page, with the specified properties schema. A database can be created with a title, properties defining the schema, and an optional description. The parent must be a page that the integration has access to.
    /// </remarks>
    public Task<Database> CreateDatabase(CreateDatabaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/databases"),
            [],
            [],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Database>(),
            CreateDatabaseError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Create a database
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Database"/> of <see cref="CreateDatabaseError"/> instance.</returns>
    /// <remarks>
    /// Creates a database as a subpage of the specified parent page, with the specified properties schema. A database can be created with a title, properties defining the schema, and an optional description. The parent must be a page that the integration has access to.
    /// </remarks>
    public Task<ApiResult<Database, CreateDatabaseError>> CreateDatabaseAsResult(CreateDatabaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/databases"),
            [],
            [],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Database>(),
            CreateDatabaseError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Query a database
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="QueryDatabaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a list of Pages and/or Databases contained in the database, filtered and ordered according to the filter and sort conditions specified in the request body. Responses are paginated and limited to 100 results per request.
    /// </remarks>
    public Task<PaginatedList> QueryDatabase(QueryDatabaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/databases/{database_id}/query"),
            [new TemplateParam("database_id", request.DatabaseId)],
            [new Param("filter_properties", request.FilterProperties)],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PaginatedList>(),
            QueryDatabaseError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Query a database
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedList"/> of <see cref="QueryDatabaseError"/> instance.</returns>
    /// <remarks>
    /// Gets a list of Pages and/or Databases contained in the database, filtered and ordered according to the filter and sort conditions specified in the request body. Responses are paginated and limited to 100 results per request.
    /// </remarks>
    public Task<ApiResult<PaginatedList, QueryDatabaseError>> QueryDatabaseAsResult(QueryDatabaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/databases/{database_id}/query"),
            [new TemplateParam("database_id", request.DatabaseId)],
            [new Param("filter_properties", request.FilterProperties)],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PaginatedList>(),
            QueryDatabaseError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Retrieve a database
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Database"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveDatabaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a Database object using the ID specified in the path. Returns the database properties schema and metadata.
    /// </remarks>
    public Task<Database> RetrieveDatabase(RetrieveDatabaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/databases/{database_id}"),
            [new TemplateParam("database_id", request.DatabaseId)],
            [],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Database>(),
            RetrieveDatabaseError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Retrieve a database
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Database"/> of <see cref="RetrieveDatabaseError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a Database object using the ID specified in the path. Returns the database properties schema and metadata.
    /// </remarks>
    public Task<ApiResult<Database, RetrieveDatabaseError>> RetrieveDatabaseAsResult(RetrieveDatabaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/databases/{database_id}"),
            [new TemplateParam("database_id", request.DatabaseId)],
            [],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Database>(),
            RetrieveDatabaseError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Update a database
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Database"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDatabaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing database's title, description, or properties schema. Only the fields specified in the request body will be updated. To remove a property from the schema, set its value to null.
    /// </remarks>
    public Task<Database> UpdateDatabase(UpdateDatabaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/databases/{database_id}"),
            [new TemplateParam("database_id", request.DatabaseId)],
            [],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Database>(),
            UpdateDatabaseError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Update a database
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Database"/> of <see cref="UpdateDatabaseError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing database's title, description, or properties schema. Only the fields specified in the request body will be updated. To remove a property from the schema, set its value to null.
    /// </remarks>
    public Task<ApiResult<Database, UpdateDatabaseError>> UpdateDatabaseAsResult(UpdateDatabaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/databases/{database_id}"),
            [new TemplateParam("database_id", request.DatabaseId)],
            [],
            [
                new HeaderParam("Notion-Version", request.NotionVersion),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Database>(),
            UpdateDatabaseError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
