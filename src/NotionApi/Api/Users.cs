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
using NotionApi.Requests.Users;

namespace NotionApi.Api;

/// <summary>
/// Users represent people or bots in a Notion workspace. Person users are human members of the workspace, while bot users represent API integrations. Use these endpoints to list users, retrieve specific users, or get information about the current bot integration.
/// </summary>
public sealed class Users
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Users(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Notion List all users
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListUsersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of Users for the workspace. Guest users are not included. The response may include person users and bot users. Results are paginated with a maximum of 100 users per request.
    /// </remarks>
    public Task<PaginatedList> ListUsers(ListUsersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users"),
            [],
            [new Param("start_cursor", request.StartCursor), new Param("page_size", request.PageSize)],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedList>(),
            ListUsersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion List all users
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaginatedList"/> of <see cref="ListUsersError"/> instance.</returns>
    /// <remarks>
    /// Returns a paginated list of Users for the workspace. Guest users are not included. The response may include person users and bot users. Results are paginated with a maximum of 100 users per request.
    /// </remarks>
    public Task<ApiResult<PaginatedList, ListUsersError>> ListUsersAsResult(ListUsersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/users"),
            [],
            [new Param("start_cursor", request.StartCursor), new Param("page_size", request.PageSize)],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedList>(),
            ListUsersError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Retrieve the bot user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="User"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveBotUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the bot User associated with the current API token. Returns information about the integration including its name, owner, and the workspace it belongs to.
    /// </remarks>
    public Task<User> RetrieveBotUser(RetrieveBotUserRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users/me"),
            [],
            [],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<User>(),
            RetrieveBotUserError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Retrieve the bot user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="User"/> of <see cref="RetrieveBotUserError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the bot User associated with the current API token. Returns information about the integration including its name, owner, and the workspace it belongs to.
    /// </remarks>
    public Task<ApiResult<User, RetrieveBotUserError>> RetrieveBotUserAsResult(RetrieveBotUserRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/users/me"),
            [],
            [],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<User>(),
            RetrieveBotUserError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Retrieve a user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="User"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a User object using the ID specified in the path. Returns user details including name, avatar, and type (person or bot).
    /// </remarks>
    public Task<User> RetrieveUser(RetrieveUserRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users/{user_id}"),
            [new TemplateParam("user_id", request.UserId)],
            [],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<User>(),
            RetrieveUserError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Notion Retrieve a user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="User"/> of <see cref="RetrieveUserError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a User object using the ID specified in the path. Returns user details including name, avatar, and type (person or bot).
    /// </remarks>
    public Task<ApiResult<User, RetrieveUserError>> RetrieveUserAsResult(RetrieveUserRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/users/{user_id}"),
            [new TemplateParam("user_id", request.UserId)],
            [],
            [new HeaderParam("Notion-Version", request.NotionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<User>(),
            RetrieveUserError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
