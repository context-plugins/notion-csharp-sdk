# Reference

> Source: [NotionApiClient](NotionApiClient.cs)

<details>
<summary><code>Task&lt;PaginatedList&gt; AppendBlockChildren(Guid blockId, BlocksChildrenRequest body, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.AppendBlockChildren(blockId, body);
    // TODO: Handle 'response' of type PaginatedList
}
catch (SdkException<AppendBlockChildrenError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>blockId</code> | <code>Guid</code> | The ID of the block to append children to. This can be a page ID to add content to a page. |
| <code>body</code> | <code>[BlocksChildrenRequest](Models/BlocksChildrenRequest.cs)</code> | - |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedList](Models/PaginatedList.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[AppendBlockChildrenError](Errors/AppendBlockChildrenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Block&gt; DeleteBlock(Guid blockId, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.DeleteBlock(blockId);
    // TODO: Handle 'response' of type Block
}
catch (SdkException<DeleteBlockError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>blockId</code> | <code>Guid</code> | The ID of the block to delete (archive). |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Block](Models/Block.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[DeleteBlockError](Errors/DeleteBlockError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Block&gt; RetrieveBlock(Guid blockId, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.RetrieveBlock(blockId);
    // TODO: Handle 'response' of type Block
}
catch (SdkException<RetrieveBlockError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>blockId</code> | <code>Guid</code> | The ID of the block to retrieve. |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Block](Models/Block.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RetrieveBlockError](Errors/RetrieveBlockError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedList&gt; RetrieveBlockChildren(Guid blockId, string? startCursor, int? pageSize, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.RetrieveBlockChildren(blockId, startCursor, pageSize);
    // TODO: Handle 'response' of type PaginatedList
}
catch (SdkException<RetrieveBlockChildrenError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>blockId</code> | <code>Guid</code> | The ID of the block whose children to retrieve. This can be a page ID to retrieve page content. |
| <code>startCursor</code> | <code>string?</code> | Pagination cursor to continue fetching results. |
| <code>pageSize</code> | <code>int?</code> | Maximum number of blocks to return (max 100). |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedList](Models/PaginatedList.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RetrieveBlockChildrenError](Errors/RetrieveBlockChildrenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Block&gt; UpdateBlock(Guid blockId, BlocksRequest body, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.UpdateBlock(blockId, body);
    // TODO: Handle 'response' of type Block
}
catch (SdkException<UpdateBlockError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>blockId</code> | <code>Guid</code> | The ID of the block to update. |
| <code>body</code> | <code>[BlocksRequest](Models/BlocksRequest.cs)</code> | - |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Block](Models/Block.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[UpdateBlockError](Errors/UpdateBlockError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

