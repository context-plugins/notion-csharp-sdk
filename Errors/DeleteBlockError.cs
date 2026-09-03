using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using NotionApi.Core.ErrorResponse;
using NotionApi.Core.Models;
using NotionApi.Models;

namespace NotionApi.Errors;

public sealed class DeleteBlockError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private DeleteBlockError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static DeleteBlockError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static DeleteBlockError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    internal static Task<DeleteBlockError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 or 404 or 429 => FromJson<Error>(response, ct).As(AsError),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteBlockErrorResponse : IErrorResponse<DeleteBlockError>
{
    public static DeleteBlockErrorResponse Instance { get; } = new();

    private DeleteBlockErrorResponse()
    {
    }

    public Task<DeleteBlockError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteBlockError.Create(response, ct);
}
