<!-- Generated file — do not edit; regenerated with the SDK. -->

# NotionApiClient — operations

Accessor: `client` · Source: `NotionApiClient.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AppendBlockChildren

- **Auth**: `options.BearerAuth`
- **Signature**: `AppendBlockChildren(Guid blockId, BlocksChildrenRequest body, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - defaults: `notionVersion` = `"2022-06-28"`
- **Returns**: `PaginatedList`
- **Error**: `SdkException<AppendBlockChildrenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 401, 404, 429] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `BlocksChildrenRequest` | `Models/BlocksChildrenRequest.cs` |
| `PaginatedList` | `Models/PaginatedList.cs` |
| `AppendBlockChildrenError` | `Errors/AppendBlockChildrenError.cs` |
| `Error` | `Models/Error.cs` |

### DeleteBlock

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteBlock(Guid blockId, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - defaults: `notionVersion` = `"2022-06-28"`
- **Returns**: `Block`
- **Error**: `SdkException<DeleteBlockError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [401, 404, 429] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Block` | `Models/Block.cs` |
| `DeleteBlockError` | `Errors/DeleteBlockError.cs` |
| `Error` | `Models/Error.cs` |

### RetrieveBlock

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrieveBlock(Guid blockId, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - defaults: `notionVersion` = `"2022-06-28"`
- **Returns**: `Block`
- **Error**: `SdkException<RetrieveBlockError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [401, 404, 429] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Block` | `Models/Block.cs` |
| `RetrieveBlockError` | `Errors/RetrieveBlockError.cs` |
| `Error` | `Models/Error.cs` |

### RetrieveBlockChildren

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrieveBlockChildren(Guid blockId, string? startCursor, int? pageSize, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `startCursor` — nullable, no default → **must pass explicitly**
  - `pageSize` — nullable, no default → **must pass explicitly**
  - defaults: `notionVersion` = `"2022-06-28"`
- **Query params (wire ← C#)**: `start_cursor` ← `startCursor`, `page_size` ← `pageSize`
- **Returns**: `PaginatedList`
- **Error**: `SdkException<RetrieveBlockChildrenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [401, 404, 429] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `PaginatedList` | `Models/PaginatedList.cs` |
| `RetrieveBlockChildrenError` | `Errors/RetrieveBlockChildrenError.cs` |
| `Error` | `Models/Error.cs` |

### UpdateBlock

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdateBlock(Guid blockId, BlocksRequest body, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - defaults: `notionVersion` = `"2022-06-28"`
- **Returns**: `Block`
- **Error**: `SdkException<UpdateBlockError>` — **Case A (typed)**
- **Error accessors**: `TryGetError(out Error)` [400, 401, 404, 429] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `BlocksRequest` | `Models/BlocksRequest.cs` |
| `Block` | `Models/Block.cs` |
| `UpdateBlockError` | `Errors/UpdateBlockError.cs` |
| `Error` | `Models/Error.cs` |

