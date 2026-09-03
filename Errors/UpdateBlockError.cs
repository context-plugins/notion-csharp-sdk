using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using NotionApi.Core.ErrorResponse;
using NotionApi.Core.Models;
using NotionApi.Models;

namespace NotionApi.Errors;

public sealed class UpdateBlockError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private UpdateBlockError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static UpdateBlockError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static UpdateBlockError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    internal static Task<UpdateBlockError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            400 or 401 or 404 or 429 => FromJson<Error>(response, ct).As(AsError),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class UpdateBlockErrorResponse : IErrorResponse<UpdateBlockError>
{
    public static UpdateBlockErrorResponse Instance { get; } = new();

    private UpdateBlockErrorResponse()
    {
    }

    public Task<UpdateBlockError> Map(HttpResponseMessage response, CancellationToken ct) =>
        UpdateBlockError.Create(response, ct);
}
