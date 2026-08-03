using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Notion.Core.ErrorResponse;
using Notion.Core.Models;
using Notion.Models;

namespace Notion.Errors;

public sealed class SearchError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private SearchError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static SearchError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static SearchError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    internal static Task<SearchError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            400 or 401 or 429 => FromJson<Error>(response, ct).As(AsError),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SearchErrorResponse : IErrorResponse<SearchError>
{
    public static SearchErrorResponse Instance { get; } = new();

    private SearchErrorResponse()
    {
    }

    public Task<SearchError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SearchError.Create(response, ct);
}
