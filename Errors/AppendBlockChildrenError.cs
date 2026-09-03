using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using NotionApi.Core.ErrorResponse;
using NotionApi.Core.Models;
using NotionApi.Models;

namespace NotionApi.Errors;

public sealed class AppendBlockChildrenError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private AppendBlockChildrenError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static AppendBlockChildrenError AsError(Error value) =>
        new(Optional<Error>.Some(value), default);

    private static AppendBlockChildrenError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    internal static Task<AppendBlockChildrenError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            400 or 401 or 404 or 429 => FromJson<Error>(response, ct).As(AsError),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class AppendBlockChildrenErrorResponse : IErrorResponse<AppendBlockChildrenError>
{
    public static AppendBlockChildrenErrorResponse Instance { get; } = new();

    private AppendBlockChildrenErrorResponse()
    {
    }

    public Task<AppendBlockChildrenError> Map(HttpResponseMessage response, CancellationToken ct) =>
        AppendBlockChildrenError.Create(response, ct);
}
