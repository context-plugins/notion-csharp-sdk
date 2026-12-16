<!-- Generated file — do not edit; regenerated with the SDK. -->

# Databases — operations

Accessor: `client.Databases` · Source: `src/NotionApi/Api/Databases.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDatabase

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateDatabase(CreateDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Database`
- **Result**: `Task<ApiResult<Database, CreateDatabaseError>> CreateDatabaseAsResult(CreateDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDatabaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDatabaseRequest` | `src/NotionApi/Requests/Databases/CreateDatabaseRequest.cs` |
| `DatabasesRequest` | `src/NotionApi/Models/DatabasesRequest.cs` |
| `Database` | `src/NotionApi/Models/Database.cs` |
| `CreateDatabaseError` | `src/NotionApi/Errors/CreateDatabaseError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### QueryDatabase

- **Auth**: `options.BearerAuth`
- **Signature**: `QueryDatabase(QueryDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatabaseId`
- **Query params (wire ← C#)**: `filter_properties` ← `FilterProperties`
- **Returns**: `PaginatedList`
- **Result**: `Task<ApiResult<PaginatedList, QueryDatabaseError>> QueryDatabaseAsResult(QueryDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<QueryDatabaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `QueryDatabaseRequest` | `src/NotionApi/Requests/Databases/QueryDatabaseRequest.cs` |
| `DatabasesQueryRequest` | `src/NotionApi/Models/DatabasesQueryRequest.cs` |
| `PaginatedList` | `src/NotionApi/Models/PaginatedList.cs` |
| `QueryDatabaseError` | `src/NotionApi/Errors/QueryDatabaseError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### RetrieveDatabase

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrieveDatabase(RetrieveDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatabaseId`
- **Returns**: `Database`
- **Result**: `Task<ApiResult<Database, RetrieveDatabaseError>> RetrieveDatabaseAsResult(RetrieveDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RetrieveDatabaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveDatabaseRequest` | `src/NotionApi/Requests/Databases/RetrieveDatabaseRequest.cs` |
| `Database` | `src/NotionApi/Models/Database.cs` |
| `RetrieveDatabaseError` | `src/NotionApi/Errors/RetrieveDatabaseError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### UpdateDatabase

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateDatabase(UpdateDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatabaseId`, `Body`
- **Returns**: `Database`
- **Result**: `Task<ApiResult<Database, UpdateDatabaseError>> UpdateDatabaseAsResult(UpdateDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDatabaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDatabaseRequest` | `src/NotionApi/Requests/Databases/UpdateDatabaseRequest.cs` |
| `DatabasesRequestUpdateDatabase` | `src/NotionApi/Models/DatabasesRequestUpdateDatabase.cs` |
| `Database` | `src/NotionApi/Models/Database.cs` |
| `UpdateDatabaseError` | `src/NotionApi/Errors/UpdateDatabaseError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

