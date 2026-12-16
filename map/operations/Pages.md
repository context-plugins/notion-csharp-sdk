<!-- Generated file — do not edit; regenerated with the SDK. -->

# Pages — operations

Accessor: `client.Pages` · Source: `src/NotionApi/Api/Pages.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePage

- **Auth**: `options.BearerAuth`
- **Signature**: `CreatePage(CreatePageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Page`
- **Result**: `Task<ApiResult<Page, CreatePageError>> CreatePageAsResult(CreatePageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePageError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePageRequest` | `src/NotionApi/Requests/Pages/CreatePageRequest.cs` |
| `PagesRequest` | `src/NotionApi/Models/PagesRequest.cs` |
| `Page` | `src/NotionApi/Models/Page.cs` |
| `CreatePageError` | `src/NotionApi/Errors/CreatePageError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### RetrievePage

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrievePage(RetrievePageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PageId`
- **Query params (wire ← C#)**: `filter_properties` ← `FilterProperties`
- **Returns**: `Page`
- **Result**: `Task<ApiResult<Page, RetrievePageError>> RetrievePageAsResult(RetrievePageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RetrievePageError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrievePageRequest` | `src/NotionApi/Requests/Pages/RetrievePageRequest.cs` |
| `Page` | `src/NotionApi/Models/Page.cs` |
| `RetrievePageError` | `src/NotionApi/Errors/RetrievePageError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### RetrievePageProperty

- **Auth**: `options.BearerAuth`
- **Signature**: `RetrievePageProperty(RetrievePagePropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PageId`, `PropertyId`
- **Query params (wire ← C#)**: `start_cursor` ← `StartCursor`, `page_size` ← `PageSize`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RetrievePagePropertyError>> RetrievePagePropertyAsResult(RetrievePagePropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RetrievePagePropertyError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrievePagePropertyRequest` | `src/NotionApi/Requests/Pages/RetrievePagePropertyRequest.cs` |
| `RetrievePagePropertyError` | `src/NotionApi/Errors/RetrievePagePropertyError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### UpdatePage

- **Auth**: `options.BearerAuth`
- **Signature**: `UpdatePage(UpdatePageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PageId`, `Body`
- **Returns**: `Page`
- **Result**: `Task<ApiResult<Page, UpdatePageError>> UpdatePageAsResult(UpdatePageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePageError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePageRequest` | `src/NotionApi/Requests/Pages/UpdatePageRequest.cs` |
| `PagesRequestUpdatePage` | `src/NotionApi/Models/PagesRequestUpdatePage.cs` |
| `Page` | `src/NotionApi/Models/Page.cs` |
| `UpdatePageError` | `src/NotionApi/Errors/UpdatePageError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

