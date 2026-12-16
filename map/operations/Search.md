<!-- Generated file — do not edit; regenerated with the SDK. -->

# Search — operations

Accessor: `client.Search` · Source: `src/NotionApi/Api/Search.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SearchInvoke

- **Auth**: `options.BearerAuth`
- **Signature**: `SearchInvoke(SearchOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PaginatedList`
- **Result**: `Task<ApiResult<PaginatedList, SearchError>> SearchInvokeAsResult(SearchOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchOperationRequest` | `src/NotionApi/Requests/Search/SearchOperationRequest.cs` |
| `SearchRequest` | `src/NotionApi/Models/SearchRequest.cs` |
| `PaginatedList` | `src/NotionApi/Models/PaginatedList.cs` |
| `SearchError` | `src/NotionApi/Errors/SearchError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

