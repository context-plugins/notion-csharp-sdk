# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [NotionApiClient](src/NotionApi/NotionApiClient.cs)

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
    var response = await client.AppendBlockChildren(new AppendBlockChildrenRequest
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

### Request

<dl>
<dd>

<code>[AppendBlockChildrenRequest](src/NotionApi/Requests/AppendBlockChildrenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedList](src/NotionApi/Models/PaginatedList.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[AppendBlockChildrenError](src/NotionApi/Errors/AppendBlockChildrenError.cs)&gt;</code>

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
    var response = await client.DeleteBlock(new DeleteBlockRequest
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

### Request

<dl>
<dd>

<code>[DeleteBlockRequest](src/NotionApi/Requests/DeleteBlockRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Block](src/NotionApi/Models/Block.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[DeleteBlockError](src/NotionApi/Errors/DeleteBlockError.cs)&gt;</code>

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
    var response = await client.RetrieveBlock(new RetrieveBlockRequest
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

### Request

<dl>
<dd>

<code>[RetrieveBlockRequest](src/NotionApi/Requests/RetrieveBlockRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Block](src/NotionApi/Models/Block.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[RetrieveBlockError](src/NotionApi/Errors/RetrieveBlockError.cs)&gt;</code>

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
    var response = await client.RetrieveBlockChildren(new RetrieveBlockChildrenRequest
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

### Request

<dl>
<dd>

<code>[RetrieveBlockChildrenRequest](src/NotionApi/Requests/RetrieveBlockChildrenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedList](src/NotionApi/Models/PaginatedList.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[RetrieveBlockChildrenError](src/NotionApi/Errors/RetrieveBlockChildrenError.cs)&gt;</code>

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
    var response = await client.UpdateBlock(new UpdateBlockRequest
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

### Request

<dl>
<dd>

<code>[UpdateBlockRequest](src/NotionApi/Requests/UpdateBlockRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Block](src/NotionApi/Models/Block.cs)</code>

**OnError**: <code>[ApiException](src/NotionApi/Core/Exceptions/ApiException.cs)&lt;[UpdateBlockError](src/NotionApi/Errors/UpdateBlockError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

