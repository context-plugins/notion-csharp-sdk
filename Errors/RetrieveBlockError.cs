using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using NotionApi.Core.ErrorResponse;
using NotionApi.Core.Models;
using NotionApi.Models;

namespace NotionApi.Errors;

public sealed class RetrieveBlockError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private RetrieveBlockError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static RetrieveBlockError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static RetrieveBlockError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    internal static Task<RetrieveBlockError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 or 404 or 429 => FromJson<Error>(response, ct).As(AsError),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class RetrieveBlockErrorResponse : IErrorResponse<RetrieveBlockError>
{
    public static RetrieveBlockErrorResponse Instance { get; } = new();

    private RetrieveBlockErrorResponse()
    {
    }

    public Task<RetrieveBlockError> Map(HttpResponseMessage response, CancellationToken ct) =>
        RetrieveBlockError.Create(response, ct);
}
