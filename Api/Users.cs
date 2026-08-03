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
    /// <param name="startCursor">Pagination cursor to continue fetching results.</param>
    /// <param name="pageSize">Maximum number of users to return (max 100).</param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ListUsersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of Users for the workspace. Guest users are not included. The response may include person users and bot users. Results are paginated with a maximum of 100 users per request.
    /// </remarks>
    public Task<PaginatedList> ListUsers(string? startCursor,
        int? pageSize,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/users"),
            [],
            [new Param("start_cursor", startCursor), new Param("page_size", pageSize)],
            [new HeaderParam("Notion-Version", notionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedList>(),
            ListUsersErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);

    /// <summary>
    /// Notion Retrieve the bot user
    /// </summary>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="User"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RetrieveBotUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the bot User associated with the current API token. Returns information about the integration including its name, owner, and the workspace it belongs to.
    /// </remarks>
    public Task<User> RetrieveBotUser(string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/users/me"),
            [],
            [],
            [new HeaderParam("Notion-Version", notionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<User>(),
            RetrieveBotUserErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);

    /// <summary>
    /// Notion Retrieve a user
    /// </summary>
    /// <param name="userId">The ID of the user to retrieve.</param>
    /// <param name="notionVersion">The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="User"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RetrieveUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a User object using the ID specified in the path. Returns user details including name, avatar, and type (person or bot).
    /// </remarks>
    public Task<User> RetrieveUser(Guid userId,
        string notionVersion = "2022-06-28",
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/users/{user_id}"),
            [new TemplateParam("user_id", userId)],
            [],
            [new HeaderParam("Notion-Version", notionVersion)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<User>(),
            RetrieveUserErrorResponse.Instance,
            [_auth.BearerAuth],
            requestOptions,
            ct);
}
