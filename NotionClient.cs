using System.Net.Http;
using Notion.Api;
using Notion.Core;
using Notion.Core.Logging;
using Notion.Core.Models;

namespace Notion;

/// <summary>
/// The Notion API allows developers to integrate with Notion workspaces programmatically. Build integrations that connect Notion with other tools, automate workflows, and manage workspace content including pages, databases, blocks, users, comments, and search. Notion is an all-in-one workspace that combines notes, tasks, wikis, and databases into a flexible, collaborative platform.
/// </summary>
public sealed class NotionClient
{
    public NotionClient(HttpClient httpClient, NotionClientOptions options)
    {
        var server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory =
            new HeadersFactory([new HeaderParam("User-Agent", "NotionClient/2022-06-28 CSharp"),
                    new HeaderParam("X-APIMatic-Lang", "CSharp"),
                    new HeaderParam("X-APIMatic-Package-Version", "2022-06-28"),
                    new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
                    new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
                    new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime)]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry);
        var httpLogger = new HttpLogger(options.Logging, "NotionClient");
        var rawClient =
            new RawClient(httpClient, urlFactory, httpStatusPolicy, headersFactory, resiliencePipelineFactory, httpLogger);
        var auth = new AuthSchemes(options);
        Blocks = new Blocks(rawClient, server, auth);
        Comments = new Comments(rawClient, server, auth);
        Databases = new Databases(rawClient, server, auth);
        Pages = new Pages(rawClient, server, auth);
        Search = new Search(rawClient, server, auth);
        Users = new Users(rawClient, server, auth);
    }

    /// <summary>
    /// Blocks are the fundamental units of content in Notion. Every page is composed of blocks, which can be paragraphs, headings, images, tables, lists, and many other types. Blocks can have children, forming a tree structure. Use these endpoints to retrieve, update, delete blocks and manage block children.
    /// </summary>
    public Blocks Blocks { get; }

    /// <summary>
    /// Comments allow integrations to read and create comments on pages and blocks within Notion. Comments support rich text content and are associated with discussion threads.
    /// </summary>
    public Comments Comments { get; }

    /// <summary>
    /// Databases are collections of Notion pages organized with a shared schema of properties. Each database defines columns (properties) that all its pages share. Databases support filtering, sorting, and querying. Use these endpoints to create, retrieve, update, and query databases.
    /// </summary>
    public Databases Databases { get; }

    /// <summary>
    /// Pages represent documents in Notion workspaces. They can exist as standalone pages or as entries within a database. Pages contain properties (metadata) and content composed of blocks. Use these endpoints to create, retrieve, update, archive, and manage page properties and content.
    /// </summary>
    public Pages Pages { get; }

    /// <summary>
    /// Search allows querying across all pages and databases that the integration has access to. Results can be filtered by object type and sorted by relevance or last edited time.
    /// </summary>
    public Search Search { get; }

    /// <summary>
    /// Users represent people or bots in a Notion workspace. Person users are human members of the workspace, while bot users represent API integrations. Use these endpoints to list users, retrieve specific users, or get information about the current bot integration.
    /// </summary>
    public Users Users { get; }
}
