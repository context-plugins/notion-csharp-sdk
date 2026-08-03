# Reference

> Source: [NotionClient](NotionClient.cs)

## Blocks

> Source: [Blocks](Api/Blocks.cs)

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
    var response = await client.Blocks.AppendBlockChildren(blockId, body);
    // TODO: Handle 'response' of type PaginatedList
}
catch (SdkException<AppendBlockChildrenError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type AppendBlockChildrenError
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
    var response = await client.Blocks.DeleteBlock(blockId);
    // TODO: Handle 'response' of type Block
}
catch (SdkException<DeleteBlockError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type DeleteBlockError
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
    var response = await client.Blocks.RetrieveBlock(blockId);
    // TODO: Handle 'response' of type Block
}
catch (SdkException<RetrieveBlockError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RetrieveBlockError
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
    var response = await client.Blocks.RetrieveBlockChildren(blockId, startCursor, pageSize);
    // TODO: Handle 'response' of type PaginatedList
}
catch (SdkException<RetrieveBlockChildrenError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RetrieveBlockChildrenError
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
    var response = await client.Blocks.UpdateBlock(blockId, body);
    // TODO: Handle 'response' of type Block
}
catch (SdkException<UpdateBlockError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type UpdateBlockError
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

## Comments

> Source: [Comments](Api/Comments.cs)

<details>
<summary><code>Task&lt;Comment&gt; CreateComment(CommentsRequest body, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.Comments.CreateComment(body);
    // TODO: Handle 'response' of type Comment
}
catch (SdkException<CreateCommentError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CreateCommentError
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
| <code>body</code> | <code>[CommentsRequest](Models/CommentsRequest.cs)</code> | - |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Comment](Models/Comment.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CreateCommentError](Errors/CreateCommentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedList&gt; ListComments(Guid blockId, string? startCursor, int? pageSize, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.Comments.ListComments(blockId, startCursor, pageSize);
    // TODO: Handle 'response' of type PaginatedList
}
catch (SdkException<ListCommentsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type ListCommentsError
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
| <code>blockId</code> | <code>Guid</code> | The ID of the block or page to retrieve comments for. |
| <code>startCursor</code> | <code>string?</code> | Pagination cursor to continue fetching results. |
| <code>pageSize</code> | <code>int?</code> | Maximum number of comments to return (max 100). |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedList](Models/PaginatedList.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[ListCommentsError](Errors/ListCommentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Databases

> Source: [Databases](Api/Databases.cs)

<details>
<summary><code>Task&lt;Database&gt; CreateDatabase(DatabasesRequest body, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.Databases.CreateDatabase(body);
    // TODO: Handle 'response' of type Database
}
catch (SdkException<CreateDatabaseError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CreateDatabaseError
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
| <code>body</code> | <code>[DatabasesRequest](Models/DatabasesRequest.cs)</code> | - |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Database](Models/Database.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CreateDatabaseError](Errors/CreateDatabaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaginatedList&gt; QueryDatabase(Guid databaseId, IReadOnlyList&lt;string&gt;? filterProperties, DatabasesQueryRequest? body, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.Databases.QueryDatabase(databaseId, filterProperties, body);
    // TODO: Handle 'response' of type PaginatedList
}
catch (SdkException<QueryDatabaseError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type QueryDatabaseError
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
| <code>databaseId</code> | <code>Guid</code> | The ID of the database to query. |
| <code>filterProperties</code> | <code>IReadOnlyList&lt;string&gt;?</code> | A list of property IDs to include in the response. Only the specified properties will be returned for each page. |
| <code>body</code> | <code>[DatabasesQueryRequest?](Models/DatabasesQueryRequest.cs)</code> | - |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedList](Models/PaginatedList.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[QueryDatabaseError](Errors/QueryDatabaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Database&gt; RetrieveDatabase(Guid databaseId, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.Databases.RetrieveDatabase(databaseId);
    // TODO: Handle 'response' of type Database
}
catch (SdkException<RetrieveDatabaseError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RetrieveDatabaseError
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
| <code>databaseId</code> | <code>Guid</code> | The ID of the database to retrieve. |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Database](Models/Database.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RetrieveDatabaseError](Errors/RetrieveDatabaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Database&gt; UpdateDatabase(Guid databaseId, DatabasesRequest1 body, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.Databases.UpdateDatabase(databaseId, body);
    // TODO: Handle 'response' of type Database
}
catch (SdkException<UpdateDatabaseError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type UpdateDatabaseError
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
| <code>databaseId</code> | <code>Guid</code> | The ID of the database to update. |
| <code>body</code> | <code>[DatabasesRequest1](Models/DatabasesRequest1.cs)</code> | - |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Database](Models/Database.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[UpdateDatabaseError](Errors/UpdateDatabaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Pages

> Source: [Pages](Api/Pages.cs)

<details>
<summary><code>Task&lt;Page&gt; CreatePage(PagesRequest body, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.Pages.CreatePage(body);
    // TODO: Handle 'response' of type Page
}
catch (SdkException<CreatePageError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CreatePageError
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
| <code>body</code> | <code>[PagesRequest](Models/PagesRequest.cs)</code> | - |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Page](Models/Page.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CreatePageError](Errors/CreatePageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Page&gt; RetrievePage(Guid pageId, IReadOnlyList&lt;string&gt;? filterProperties, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.Pages.RetrievePage(pageId, filterProperties);
    // TODO: Handle 'response' of type Page
}
catch (SdkException<RetrievePageError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RetrievePageError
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
| <code>pageId</code> | <code>Guid</code> | The ID of the page to retrieve. |
| <code>filterProperties</code> | <code>IReadOnlyList&lt;string&gt;?</code> | A list of page property value IDs to include in the response. If provided, only the specified properties will be returned. |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Page](Models/Page.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RetrievePageError](Errors/RetrievePageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;object&gt; RetrievePageProperty(Guid pageId, string propertyId, string? startCursor, int? pageSize, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.Pages.RetrievePageProperty(pageId, propertyId, startCursor, pageSize);
    // TODO: Handle 'response' of type object
}
catch (SdkException<RetrievePagePropertyError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RetrievePagePropertyError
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
| <code>pageId</code> | <code>Guid</code> | The ID of the page. |
| <code>propertyId</code> | <code>string</code> | The ID of the property to retrieve. |
| <code>startCursor</code> | <code>string?</code> | Pagination cursor for paginated property types. If supplied, returns results starting after the cursor. |
| <code>pageSize</code> | <code>int?</code> | Maximum number of property items to return (max 100). |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>object</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RetrievePagePropertyError](Errors/RetrievePagePropertyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Page&gt; UpdatePage(Guid pageId, PagesRequest1 body, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.Pages.UpdatePage(pageId, body);
    // TODO: Handle 'response' of type Page
}
catch (SdkException<UpdatePageError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type UpdatePageError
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
| <code>pageId</code> | <code>Guid</code> | The ID of the page to update. |
| <code>body</code> | <code>[PagesRequest1](Models/PagesRequest1.cs)</code> | - |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Page](Models/Page.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[UpdatePageError](Errors/UpdatePageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Search

> Source: [Search](Api/Search.cs)

<details>
<summary><code>Task&lt;PaginatedList&gt; SearchInvoke(SearchRequest? body, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.Search.SearchInvoke(body);
    // TODO: Handle 'response' of type PaginatedList
}
catch (SdkException<SearchError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SearchError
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
| <code>body</code> | <code>[SearchRequest?](Models/SearchRequest.cs)</code> | - |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedList](Models/PaginatedList.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SearchError](Errors/SearchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Users

> Source: [Users](Api/Users.cs)

<details>
<summary><code>Task&lt;PaginatedList&gt; ListUsers(string? startCursor, int? pageSize, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.Users.ListUsers(startCursor, pageSize);
    // TODO: Handle 'response' of type PaginatedList
}
catch (SdkException<ListUsersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type ListUsersError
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
| <code>startCursor</code> | <code>string?</code> | Pagination cursor to continue fetching results. |
| <code>pageSize</code> | <code>int?</code> | Maximum number of users to return (max 100). |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaginatedList](Models/PaginatedList.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[ListUsersError](Errors/ListUsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;User&gt; RetrieveBotUser(string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.Users.RetrieveBotUser();
    // TODO: Handle 'response' of type User
}
catch (SdkException<RetrieveBotUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RetrieveBotUserError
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
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[User](Models/User.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RetrieveBotUserError](Errors/RetrieveBotUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;User&gt; RetrieveUser(Guid userId, string notionVersion = "2022-06-28", RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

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
    var response = await client.Users.RetrieveUser(userId);
    // TODO: Handle 'response' of type User
}
catch (SdkException<RetrieveUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RetrieveUserError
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
| <code>userId</code> | <code>Guid</code> | The ID of the user to retrieve. |
| <code>notionVersion</code> | <code>string</code> | The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.<br>**Default**: "2022-06-28" |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[User](Models/User.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RetrieveUserError](Errors/RetrieveUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

