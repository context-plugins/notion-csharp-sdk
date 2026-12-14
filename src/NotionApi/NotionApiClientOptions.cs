using System;
using System.Collections.Generic;
using NotionApi.Core.Authentication;
using NotionApi.Core.Configuration;
using NotionApi.Core.Hooks;
using NotionApi.Servers;

namespace NotionApi;

public class NotionApiClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = new();
    public LoggingOptions Logging { get; set; } = new();
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;
    public ServerOptions Server { get; set; } = new();
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);
    /// <summary>
    /// Maximum time to wait for the next frame of a streaming (SSE) response before the stream is
    /// torn down with a timeout. Bounds only the wait for the server between frames, never the
    /// caller's own processing time. Set to <c>System.Threading.Timeout.InfiniteTimeSpan</c> to wait
    /// indefinitely.
    /// </summary>
    public TimeSpan StreamReadTimeout { get; set; } = TimeSpan.FromSeconds(60);
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    /// <summary>
    /// Notion API uses bearer token authentication. Obtain an integration token from https://www.notion.so/my-integrations. Pass the token in the Authorization header as "Bearer {token}".
    /// </summary>
    public string? BearerAuth { get; set; }
    public CredentialProvider<string>? BearerAuthProvider { get; set; }
}
