using Microsoft.Extensions.Logging;

namespace Notion.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }
}
