<!-- Generated file — do not edit; regenerated with the SDK. -->

# Comments — operations

Accessor: `client.Comments` · Source: `src/NotionApi/Api/Comments.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateComment

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateComment(CreateCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Comment`
- **Result**: `Task<ApiResult<Comment, CreateCommentError>> CreateCommentAsResult(CreateCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCommentRequest` | `src/NotionApi/Requests/Comments/CreateCommentRequest.cs` |
| `CommentsRequest` | `src/NotionApi/Models/CommentsRequest.cs` |
| `Comment` | `src/NotionApi/Models/Comment.cs` |
| `CreateCommentError` | `src/NotionApi/Errors/CreateCommentError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

### ListComments

- **Auth**: `options.BearerAuth`
- **Signature**: `ListComments(ListCommentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BlockId`
- **Query params (wire ← C#)**: `block_id` ← `BlockId`, `start_cursor` ← `StartCursor`, `page_size` ← `PageSize`
- **Returns**: `PaginatedList`
- **Result**: `Task<ApiResult<PaginatedList, ListCommentsError>> ListCommentsAsResult(ListCommentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCommentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCommentsRequest` | `src/NotionApi/Requests/Comments/ListCommentsRequest.cs` |
| `PaginatedList` | `src/NotionApi/Models/PaginatedList.cs` |
| `ListCommentsError` | `src/NotionApi/Errors/ListCommentsError.cs` |
| `Error` | `src/NotionApi/Models/Error.cs` |

