using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Notion.Core.ErrorResponse;
using Notion.Core.Models;
using Notion.Models;

namespace Notion.Errors;

public sealed class RetrieveDatabaseError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private RetrieveDatabaseError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static RetrieveDatabaseError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static RetrieveDatabaseError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    internal static Task<RetrieveDatabaseError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 or 404 or 429 => FromJson<Error>(response, ct).As(AsError),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class RetrieveDatabaseErrorResponse : IErrorResponse<RetrieveDatabaseError>
{
    public static RetrieveDatabaseErrorResponse Instance { get; } = new();

    private RetrieveDatabaseErrorResponse()
    {
    }

    public Task<RetrieveDatabaseError> Map(HttpResponseMessage response, CancellationToken ct) =>
        RetrieveDatabaseError.Create(response, ct);
}
