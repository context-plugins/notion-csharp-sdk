<!-- Generated file — do not edit; regenerated with the SDK. -->

# NotionApiClient — operations

Accessor: `client` · Source: `src/NotionApi/NotionApiClient.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AppendBlockChildren

- **Auth**: `options.BearerAuth`
- **Signature**: `AppendBlockChildren(AppendBlockChildrenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BlockId`, `Body`
- **Returns**: `PaginatedList`
- **Error**: `ApiException<AppendBlockChildrenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AppendBlockChildrenRequest` | `src/NotionApi/Requests/AppendBlockChildrenRequest.cs` |
| `BlocksChildrenRequest` | `src/NotionApi/Models/BlocksChildrenRequest.cs` |
| `PaginatedList` | `src/NotionApi/Models/PaginatedList.cs` |
| `AppendBlockChildrenError` | `src/NotionApi/Errors/AppendBlockChildrenError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### DeleteBlock

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteBlock(DeleteBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BlockId`
- **Returns**: `Block`
- **Error**: `ApiException<DeleteBlockError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBlockRequest` | `src/NotionApi/Requests/DeleteBlockRequest.cs` |
| `Block` | `src/NotionApi/Models/Block.cs` |
| `DeleteBlockError` | `src/NotionApi/Errors/DeleteBlockError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### RetrieveBlock

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrieveBlock(RetrieveBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BlockId`
- **Returns**: `Block`
- **Error**: `ApiException<RetrieveBlockError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveBlockRequest` | `src/NotionApi/Requests/RetrieveBlockRequest.cs` |
| `Block` | `src/NotionApi/Models/Block.cs` |
| `RetrieveBlockError` | `src/NotionApi/Errors/RetrieveBlockError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### RetrieveBlockChildren

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrieveBlockChildren(RetrieveBlockChildrenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BlockId`
- **Query params (wire ← C#)**: `start_cursor` ← `StartCursor`, `page_size` ← `PageSize`
- **Returns**: `PaginatedList`
- **Error**: `ApiException<RetrieveBlockChildrenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveBlockChildrenRequest` | `src/NotionApi/Requests/RetrieveBlockChildrenRequest.cs` |
| `PaginatedList` | `src/NotionApi/Models/PaginatedList.cs` |
| `RetrieveBlockChildrenError` | `src/NotionApi/Errors/RetrieveBlockChildrenError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### UpdateBlock

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateBlock(UpdateBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BlockId`, `Body`
- **Returns**: `Block`
- **Error**: `ApiException<UpdateBlockError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBlockRequest` | `src/NotionApi/Requests/UpdateBlockRequest.cs` |
| `BlocksRequest` | `src/NotionApi/Models/BlocksRequest.cs` |
| `Block` | `src/NotionApi/Models/Block.cs` |
| `UpdateBlockError` | `src/NotionApi/Errors/UpdateBlockError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

