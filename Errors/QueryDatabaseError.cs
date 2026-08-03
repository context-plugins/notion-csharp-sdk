using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Notion.Core.ErrorResponse;
using Notion.Core.Models;
using Notion.Models;

namespace Notion.Errors;

public sealed class QueryDatabaseError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private QueryDatabaseError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static QueryDatabaseError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static QueryDatabaseError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    internal static Task<QueryDatabaseError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            400 or 401 or 404 or 429 => FromJson<Error>(response, ct).As(AsError),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class QueryDatabaseErrorResponse : IErrorResponse<QueryDatabaseError>
{
    public static QueryDatabaseErrorResponse Instance { get; } = new();

    private QueryDatabaseErrorResponse()
    {
    }

    public Task<QueryDatabaseError> Map(HttpResponseMessage response, CancellationToken ct) =>
        QueryDatabaseError.Create(response, ct);
}
