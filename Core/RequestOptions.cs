using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using NotionApi.Core.Hooks;

namespace NotionApi.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }

    public IReadOnlyList<SdkHook>? Hooks { get; init; }
}
