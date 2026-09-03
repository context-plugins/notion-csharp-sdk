using System.Collections.Generic;
using NotionApi.Core.Configuration;
using NotionApi.Core.Hooks;
using NotionApi.Servers;

namespace NotionApi;

public class NotionApiClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = RetryOptions.Default();
    public LoggingOptions Logging { get; set; } = new();
    public ServerOptions Server { get; set; } = new();
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    /// <summary>
    /// Notion API uses bearer token authentication. Obtain an integration token from https://www.notion.so/my-integrations. Pass the token in the Authorization header as "Bearer {token}".
    /// </summary>
    public string? BearerAuth { get; set; }
}
