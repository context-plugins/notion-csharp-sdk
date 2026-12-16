# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [NotionApiClient](src/NotionApi/NotionApiClient.cs)

## Blocks

> Source: [Blocks](src/NotionApi/Api/Blocks.cs)

<details>
<summary><code>Task&lt;PaginatedList&gt; AppendBlockChildren(AppendBlockChildrenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates and appends new children blocks to the parent block specified by block_id. Returns the updated parent block. Blocks can be appended to pages, or to other blocks that support children. The maximum number of blocks that can be appended in a single request is 100.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Blocks.AppendBlockChildren(new AppendBlockChildrenRequest
    {
        BlockId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        NotionVersion = "2022-06-28",
        Body = new BlocksChildrenRequest
        {
            Children = [
                new Block
                {
                    Object = ObjectBlock.Block,
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
                    Type = TypeBlock.Paragraph,
                    CreatedTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
                    LastEditedTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
                    HasChildren = true,
                },
            ],
        },
    });
    // TODO: Handle 'response' of type PaginatedList
}
catch (ApiException<AppendBlockChildrenError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Blocks.AppendBlockChildrenAsResult(new AppendBlockChildrenRequest
{
    BlockId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    NotionVersion = "2022-06-28",
    Body = new BlocksChildrenRequest
    {
        Children = [
            new Block
            {
                Object = ObjectBlock.Block,
                Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
                Type = TypeBlock.Paragraph,
                CreatedTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
                LastEditedTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
                HasChildren = true,
            },
        ],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AppendBlockChildrenRequest](src/NotionApi/Requests/Blocks/AppendBlockChildrenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedList](src/NotionApi/Models/PaginatedList.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[AppendBlockChildrenError](src/NotionApi/Errors/AppendBlockChildrenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedList, AppendBlockChildrenError&gt;&gt; AppendBlockChildrenAsResult(AppendBlockChildrenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Block&gt; DeleteBlock(DeleteBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets a Block object, including page blocks, to archived: true using the ID specified in the path. This is equivalent to trashing the block in the Notion UI. To restore an archived block, use the update block endpoint to set archived to false.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Blocks.DeleteBlock(new DeleteBlockRequest
    {
        BlockId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        NotionVersion = "2022-06-28",
    });
    // TODO: Handle 'response' of type Block
}
catch (ApiException<DeleteBlockError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Blocks.DeleteBlockAsResult(new DeleteBlockRequest
{
    BlockId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    NotionVersion = "2022-06-28",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Block
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBlockRequest](src/NotionApi/Requests/Blocks/DeleteBlockRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Block](src/NotionApi/Models/Block.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[DeleteBlockError](src/NotionApi/Errors/DeleteBlockError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Block, DeleteBlockError&gt;&gt; DeleteBlockAsResult(DeleteBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Block&gt; RetrieveBlock(RetrieveBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a Block object using the ID specified in the path. If the block is a page, the page properties will be returned. The block's children are not included; use the retrieve block children endpoint to get them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Blocks.RetrieveBlock(new RetrieveBlockRequest
    {
        BlockId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        NotionVersion = "2022-06-28",
    });
    // TODO: Handle 'response' of type Block
}
catch (ApiException<RetrieveBlockError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Blocks.RetrieveBlockAsResult(new RetrieveBlockRequest
{
    BlockId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    NotionVersion = "2022-06-28",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Block
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveBlockRequest](src/NotionApi/Requests/Blocks/RetrieveBlockRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Block](src/NotionApi/Models/Block.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[RetrieveBlockError](src/NotionApi/Errors/RetrieveBlockError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Block, RetrieveBlockError&gt;&gt; RetrieveBlockAsResult(RetrieveBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedList&gt; RetrieveBlockChildren(RetrieveBlockChildrenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated array of child block objects contained in the block using the ID specified. This is used to read page content by passing a page ID as the block_id. Responses include a maximum of 100 blocks per request and are returned in the order they appear in the parent block.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Blocks.RetrieveBlockChildren(new RetrieveBlockChildrenRequest
    {
        BlockId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        NotionVersion = "2022-06-28",
    });
    // TODO: Handle 'response' of type PaginatedList
}
catch (ApiException<RetrieveBlockChildrenError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Blocks.RetrieveBlockChildrenAsResult(new RetrieveBlockChildrenRequest
{
    BlockId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    NotionVersion = "2022-06-28",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveBlockChildrenRequest](src/NotionApi/Requests/Blocks/RetrieveBlockChildrenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedList](src/NotionApi/Models/PaginatedList.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[RetrieveBlockChildrenError](src/NotionApi/Errors/RetrieveBlockChildrenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedList, RetrieveBlockChildrenError&gt;&gt; RetrieveBlockChildrenAsResult(RetrieveBlockChildrenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Block&gt; UpdateBlock(UpdateBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the content of a block. The fields that can be updated depend on the block type. Blocks can also be archived by setting the archived field to true.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Blocks.UpdateBlock(new UpdateBlockRequest
    {
        BlockId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        NotionVersion = "2022-06-28",
        Body = new BlocksRequest(),
    });
    // TODO: Handle 'response' of type Block
}
catch (ApiException<UpdateBlockError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Blocks.UpdateBlockAsResult(new UpdateBlockRequest
{
    BlockId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    NotionVersion = "2022-06-28",
    Body = new BlocksRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Block
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateBlockRequest](src/NotionApi/Requests/Blocks/UpdateBlockRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Block](src/NotionApi/Models/Block.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[UpdateBlockError](src/NotionApi/Errors/UpdateBlockError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Block, UpdateBlockError&gt;&gt; UpdateBlockAsResult(UpdateBlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Comments

> Source: [Comments](src/NotionApi/Api/Comments.cs)

<details>
<summary><code>Task&lt;Comment&gt; CreateComment(CreateCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a comment on a page or in an existing discussion thread. The integration must have comment capabilities to use this endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Comments.CreateComment(new CreateCommentRequest
    {
        NotionVersion = "2022-06-28",
        Body = new CommentsRequest
        {
            RichText = [new RichText { Type = TypeNotionApi.Text, PlainText = "some example string" }],
        },
    });
    // TODO: Handle 'response' of type Comment
}
catch (ApiException<CreateCommentError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Comments.CreateCommentAsResult(new CreateCommentRequest
{
    NotionVersion = "2022-06-28",
    Body = new CommentsRequest
    {
        RichText = [new RichText { Type = TypeNotionApi.Text, PlainText = "some example string" }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Comment
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCommentRequest](src/NotionApi/Requests/Comments/CreateCommentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Comment](src/NotionApi/Models/Comment.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[CreateCommentError](src/NotionApi/Errors/CreateCommentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Comment, CreateCommentError&gt;&gt; CreateCommentAsResult(CreateCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedList&gt; ListComments(ListCommentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of unresolved comments from a page or block. Requires the integration to have read comment capabilities.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Comments.ListComments(new ListCommentsRequest
    {
        BlockId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        NotionVersion = "2022-06-28",
    });
    // TODO: Handle 'response' of type PaginatedList
}
catch (ApiException<ListCommentsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Comments.ListCommentsAsResult(new ListCommentsRequest
{
    BlockId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    NotionVersion = "2022-06-28",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCommentsRequest](src/NotionApi/Requests/Comments/ListCommentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedList](src/NotionApi/Models/PaginatedList.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[ListCommentsError](src/NotionApi/Errors/ListCommentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedList, ListCommentsError&gt;&gt; ListCommentsAsResult(ListCommentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Databases

> Source: [Databases](src/NotionApi/Api/Databases.cs)

<details>
<summary><code>Task&lt;Database&gt; CreateDatabase(CreateDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a database as a subpage of the specified parent page, with the specified properties schema. A database can be created with a title, properties defining the schema, and an optional description. The parent must be a page that the integration has access to.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Databases.CreateDatabase(new CreateDatabaseRequest
    {
        NotionVersion = "2022-06-28",
        Body = new DatabasesRequest
        {
            Parent = new ParentNotionApiWithDatabaseId { Type = TypeParentNotionApi.DatabaseId },
            Properties = new Dictionary<string, PropertySchema> { ["key"] = new PropertySchema() },
        },
    });
    // TODO: Handle 'response' of type Database
}
catch (ApiException<CreateDatabaseError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Databases.CreateDatabaseAsResult(new CreateDatabaseRequest
{
    NotionVersion = "2022-06-28",
    Body = new DatabasesRequest
    {
        Parent = new ParentNotionApiWithDatabaseId { Type = TypeParentNotionApi.DatabaseId },
        Properties = new Dictionary<string, PropertySchema> { ["key"] = new PropertySchema() },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Database
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDatabaseRequest](src/NotionApi/Requests/Databases/CreateDatabaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Database](src/NotionApi/Models/Database.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[CreateDatabaseError](src/NotionApi/Errors/CreateDatabaseError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Database, CreateDatabaseError&gt;&gt; CreateDatabaseAsResult(CreateDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedList&gt; QueryDatabase(QueryDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of Pages and/or Databases contained in the database, filtered and ordered according to the filter and sort conditions specified in the request body. Responses are paginated and limited to 100 results per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Databases.QueryDatabase(new QueryDatabaseRequest
    {
        DatabaseId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        NotionVersion = "2022-06-28",
    });
    // TODO: Handle 'response' of type PaginatedList
}
catch (ApiException<QueryDatabaseError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Databases.QueryDatabaseAsResult(new QueryDatabaseRequest
{
    DatabaseId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    NotionVersion = "2022-06-28",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[QueryDatabaseRequest](src/NotionApi/Requests/Databases/QueryDatabaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedList](src/NotionApi/Models/PaginatedList.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[QueryDatabaseError](src/NotionApi/Errors/QueryDatabaseError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedList, QueryDatabaseError&gt;&gt; QueryDatabaseAsResult(QueryDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Database&gt; RetrieveDatabase(RetrieveDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a Database object using the ID specified in the path. Returns the database properties schema and metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Databases.RetrieveDatabase(new RetrieveDatabaseRequest
    {
        DatabaseId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        NotionVersion = "2022-06-28",
    });
    // TODO: Handle 'response' of type Database
}
catch (ApiException<RetrieveDatabaseError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Databases.RetrieveDatabaseAsResult(new RetrieveDatabaseRequest
{
    DatabaseId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    NotionVersion = "2022-06-28",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Database
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveDatabaseRequest](src/NotionApi/Requests/Databases/RetrieveDatabaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Database](src/NotionApi/Models/Database.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[RetrieveDatabaseError](src/NotionApi/Errors/RetrieveDatabaseError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Database, RetrieveDatabaseError&gt;&gt; RetrieveDatabaseAsResult(RetrieveDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Database&gt; UpdateDatabase(UpdateDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing database's title, description, or properties schema. Only the fields specified in the request body will be updated. To remove a property from the schema, set its value to null.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Databases.UpdateDatabase(new UpdateDatabaseRequest
    {
        DatabaseId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        NotionVersion = "2022-06-28",
        Body = new DatabasesRequestUpdateDatabase(),
    });
    // TODO: Handle 'response' of type Database
}
catch (ApiException<UpdateDatabaseError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Databases.UpdateDatabaseAsResult(new UpdateDatabaseRequest
{
    DatabaseId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    NotionVersion = "2022-06-28",
    Body = new DatabasesRequestUpdateDatabase(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Database
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDatabaseRequest](src/NotionApi/Requests/Databases/UpdateDatabaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Database](src/NotionApi/Models/Database.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[UpdateDatabaseError](src/NotionApi/Errors/UpdateDatabaseError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Database, UpdateDatabaseError&gt;&gt; UpdateDatabaseAsResult(UpdateDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Pages

> Source: [Pages](src/NotionApi/Api/Pages.cs)

<details>
<summary><code>Task&lt;Page&gt; CreatePage(CreatePageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new page that is a child of an existing page or database. If the parent is a database, the property values of the new page must conform to the parent database's schema. The request body must include a parent and properties. Page content can optionally be provided as an array of block objects in the children field.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Pages.CreatePage(new CreatePageRequest
    {
        NotionVersion = "2022-06-28",
        Body = new PagesRequest
        {
            Parent = new ParentNotionApiWithDatabaseId { Type = TypeParentNotionApi.DatabaseId },
            Properties = new Dictionary<string, JsonElement>(),
        },
    });
    // TODO: Handle 'response' of type Page
}
catch (ApiException<CreatePageError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Pages.CreatePageAsResult(new CreatePageRequest
{
    NotionVersion = "2022-06-28",
    Body = new PagesRequest
    {
        Parent = new ParentNotionApiWithDatabaseId { Type = TypeParentNotionApi.DatabaseId },
        Properties = new Dictionary<string, JsonElement>(),
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Page
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePageRequest](src/NotionApi/Requests/Pages/CreatePageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Page](src/NotionApi/Models/Page.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[CreatePageError](src/NotionApi/Errors/CreatePageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Page, CreatePageError&gt;&gt; CreatePageAsResult(CreatePageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Page&gt; RetrievePage(RetrievePageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a Page object using the ID specified in the path. Returns page properties but not page content (blocks). To retrieve page content, use the retrieve block children endpoint on the page ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Pages.RetrievePage(new RetrievePageRequest
    {
        PageId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        NotionVersion = "2022-06-28",
    });
    // TODO: Handle 'response' of type Page
}
catch (ApiException<RetrievePageError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Pages.RetrievePageAsResult(new RetrievePageRequest
{
    PageId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    NotionVersion = "2022-06-28",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Page
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrievePageRequest](src/NotionApi/Requests/Pages/RetrievePageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Page](src/NotionApi/Models/Page.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[RetrievePageError](src/NotionApi/Errors/RetrievePageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Page, RetrievePageError&gt;&gt; RetrievePageAsResult(RetrievePageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RetrievePageProperty(RetrievePagePropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a property item from a page. For paginated properties like rich text, relation, rollup, and people, this endpoint returns a paginated list. For all other property types, it returns a single property item.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Pages.RetrievePageProperty(new RetrievePagePropertyRequest
    {
        PageId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        PropertyId = "some example string",
        NotionVersion = "2022-06-28",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RetrievePagePropertyError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Pages.RetrievePagePropertyAsResult(new RetrievePagePropertyRequest
{
    PageId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    PropertyId = "some example string",
    NotionVersion = "2022-06-28",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrievePagePropertyRequest](src/NotionApi/Requests/Pages/RetrievePagePropertyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[RetrievePagePropertyError](src/NotionApi/Errors/RetrievePagePropertyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, RetrievePagePropertyError&gt;&gt; RetrievePagePropertyAsResult(RetrievePagePropertyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Page&gt; UpdatePage(UpdatePageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the properties of a page. Only the properties specified in the request body will be updated. Properties that are not included will remain unchanged. Can also update the page icon, cover, and archived status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Pages.UpdatePage(new UpdatePageRequest
    {
        PageId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        NotionVersion = "2022-06-28",
        Body = new PagesRequestUpdatePage(),
    });
    // TODO: Handle 'response' of type Page
}
catch (ApiException<UpdatePageError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Pages.UpdatePageAsResult(new UpdatePageRequest
{
    PageId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    NotionVersion = "2022-06-28",
    Body = new PagesRequestUpdatePage(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Page
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePageRequest](src/NotionApi/Requests/Pages/UpdatePageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Page](src/NotionApi/Models/Page.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[UpdatePageError](src/NotionApi/Errors/UpdatePageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Page, UpdatePageError&gt;&gt; UpdatePageAsResult(UpdatePageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Search

> Source: [Search](src/NotionApi/Api/Search.cs)

<details>
<summary><code>Task&lt;PaginatedList&gt; SearchInvoke(SearchOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches all parent or child pages and databases that have been shared with an integration. Returns results based on the query, filter, and sort parameters. Results are sorted by relevance by default but can be sorted by last_edited_time. The search indexing may not be immediate, so recently created or updated objects may not appear right away.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchInvoke(new SearchOperationRequest { NotionVersion = "2022-06-28" });
    // TODO: Handle 'response' of type PaginatedList
}
catch (ApiException<SearchError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Search.SearchInvokeAsResult(new SearchOperationRequest { NotionVersion = "2022-06-28" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchOperationRequest](src/NotionApi/Requests/Search/SearchOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedList](src/NotionApi/Models/PaginatedList.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[SearchError](src/NotionApi/Errors/SearchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedList, SearchError&gt;&gt; SearchInvokeAsResult(SearchOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Users

> Source: [Users](src/NotionApi/Api/Users.cs)

<details>
<summary><code>Task&lt;PaginatedList&gt; ListUsers(ListUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of Users for the workspace. Guest users are not included. The response may include person users and bot users. Results are paginated with a maximum of 100 users per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.ListUsers(new ListUsersRequest { NotionVersion = "2022-06-28" });
    // TODO: Handle 'response' of type PaginatedList
}
catch (ApiException<ListUsersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Users.ListUsersAsResult(new ListUsersRequest { NotionVersion = "2022-06-28" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaginatedList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUsersRequest](src/NotionApi/Requests/Users/ListUsersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedList](src/NotionApi/Models/PaginatedList.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[ListUsersError](src/NotionApi/Errors/ListUsersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaginatedList, ListUsersError&gt;&gt; ListUsersAsResult(ListUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;User&gt; RetrieveBotUser(RetrieveBotUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the bot User associated with the current API token. Returns information about the integration including its name, owner, and the workspace it belongs to.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.RetrieveBotUser(new RetrieveBotUserRequest { NotionVersion = "2022-06-28" });
    // TODO: Handle 'response' of type User
}
catch (ApiException<RetrieveBotUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Users.RetrieveBotUserAsResult(new RetrieveBotUserRequest { NotionVersion = "2022-06-28" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type User
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveBotUserRequest](src/NotionApi/Requests/Users/RetrieveBotUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[User](src/NotionApi/Models/User.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[RetrieveBotUserError](src/NotionApi/Errors/RetrieveBotUserError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;User, RetrieveBotUserError&gt;&gt; RetrieveBotUserAsResult(RetrieveBotUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;User&gt; RetrieveUser(RetrieveUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a User object using the ID specified in the path. Returns user details including name, avatar, and type (person or bot).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.RetrieveUser(new RetrieveUserRequest
    {
        UserId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        NotionVersion = "2022-06-28",
    });
    // TODO: Handle 'response' of type User
}
catch (ApiException<RetrieveUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Users.RetrieveUserAsResult(new RetrieveUserRequest
{
    UserId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    NotionVersion = "2022-06-28",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type User
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveUserRequest](src/NotionApi/Requests/Users/RetrieveUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[User](src/NotionApi/Models/User.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[RetrieveUserError](src/NotionApi/Errors/RetrieveUserError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;User, RetrieveUserError&gt;&gt; RetrieveUserAsResult(RetrieveUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

