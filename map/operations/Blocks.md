<!-- Generated file — do not edit; regenerated with the SDK. -->

# Blocks — operations

Accessor: `client.Blocks` · Source: `src/NotionApi/Api/Blocks.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AppendBlockChildren

- **Auth**: `options.BearerAuth`
- **Signature**: `AppendBlockChildren(AppendBlockChildrenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BlockId`, `Body`
- **Returns**: `PaginatedList`
- **Result**: `Task<ApiResult<PaginatedList, AppendBlockChildrenError>> AppendBlockChildrenAsResult(AppendBlockChildrenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AppendBlockChildrenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AppendBlockChildrenRequest` | `src/NotionApi/Requests/Blocks/AppendBlockChildrenRequest.cs` |
| `BlocksChildrenRequest` | `src/NotionApi/Models/BlocksChildrenRequest.cs` |
| `PaginatedList` | `src/NotionApi/Models/PaginatedList.cs` |
| `AppendBlockChildrenError` | `src/NotionApi/Errors/AppendBlockChildrenError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### DeleteBlock

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteBlock(DeleteBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BlockId`
- **Returns**: `Block`
- **Result**: `Task<ApiResult<Block, DeleteBlockError>> DeleteBlockAsResult(DeleteBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteBlockError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBlockRequest` | `src/NotionApi/Requests/Blocks/DeleteBlockRequest.cs` |
| `Block` | `src/NotionApi/Models/Block.cs` |
| `DeleteBlockError` | `src/NotionApi/Errors/DeleteBlockError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### RetrieveBlock

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrieveBlock(RetrieveBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BlockId`
- **Returns**: `Block`
- **Result**: `Task<ApiResult<Block, RetrieveBlockError>> RetrieveBlockAsResult(RetrieveBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RetrieveBlockError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveBlockRequest` | `src/NotionApi/Requests/Blocks/RetrieveBlockRequest.cs` |
| `Block` | `src/NotionApi/Models/Block.cs` |
| `RetrieveBlockError` | `src/NotionApi/Errors/RetrieveBlockError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### RetrieveBlockChildren

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrieveBlockChildren(RetrieveBlockChildrenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BlockId`
- **Query params (wire ← C#)**: `start_cursor` ← `StartCursor`, `page_size` ← `PageSize`
- **Returns**: `PaginatedList`
- **Result**: `Task<ApiResult<PaginatedList, RetrieveBlockChildrenError>> RetrieveBlockChildrenAsResult(RetrieveBlockChildrenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RetrieveBlockChildrenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveBlockChildrenRequest` | `src/NotionApi/Requests/Blocks/RetrieveBlockChildrenRequest.cs` |
| `PaginatedList` | `src/NotionApi/Models/PaginatedList.cs` |
| `RetrieveBlockChildrenError` | `src/NotionApi/Errors/RetrieveBlockChildrenError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### UpdateBlock

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateBlock(UpdateBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BlockId`, `Body`
- **Returns**: `Block`
- **Result**: `Task<ApiResult<Block, UpdateBlockError>> UpdateBlockAsResult(UpdateBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBlockError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBlockRequest` | `src/NotionApi/Requests/Blocks/UpdateBlockRequest.cs` |
| `BlocksRequest` | `src/NotionApi/Models/BlocksRequest.cs` |
| `Block` | `src/NotionApi/Models/Block.cs` |
| `UpdateBlockError` | `src/NotionApi/Errors/UpdateBlockError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

