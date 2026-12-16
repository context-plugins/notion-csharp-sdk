<!-- Generated file — do not edit; regenerated with the SDK. -->

# Users — operations

Accessor: `client.Users` · Source: `src/NotionApi/Api/Users.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListUsers

- **Auth**: `options.BearerAuth`
- **Signature**: `ListUsers(ListUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `start_cursor` ← `StartCursor`, `page_size` ← `PageSize`
- **Returns**: `PaginatedList`
- **Result**: `Task<ApiResult<PaginatedList, ListUsersError>> ListUsersAsResult(ListUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListUsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUsersRequest` | `src/NotionApi/Requests/Users/ListUsersRequest.cs` |
| `PaginatedList` | `src/NotionApi/Models/PaginatedList.cs` |
| `ListUsersError` | `src/NotionApi/Errors/ListUsersError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### RetrieveBotUser

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrieveBotUser(RetrieveBotUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `User`
- **Result**: `Task<ApiResult<User, RetrieveBotUserError>> RetrieveBotUserAsResult(RetrieveBotUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RetrieveBotUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveBotUserRequest` | `src/NotionApi/Requests/Users/RetrieveBotUserRequest.cs` |
| `User` | `src/NotionApi/Models/User.cs` |
| `RetrieveBotUserError` | `src/NotionApi/Errors/RetrieveBotUserError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### RetrieveUser

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrieveUser(RetrieveUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`
- **Returns**: `User`
- **Result**: `Task<ApiResult<User, RetrieveUserError>> RetrieveUserAsResult(RetrieveUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RetrieveUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveUserRequest` | `src/NotionApi/Requests/Users/RetrieveUserRequest.cs` |
| `User` | `src/NotionApi/Models/User.cs` |
| `RetrieveUserError` | `src/NotionApi/Errors/RetrieveUserError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

