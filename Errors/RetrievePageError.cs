using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Notion.Core.ErrorResponse;
using Notion.Core.Models;
using Notion.Models;

namespace Notion.Errors;

public sealed class RetrievePageError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private RetrievePageError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static RetrievePageError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static RetrievePageError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    internal static Task<RetrievePageError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 or 404 or 429 => FromJson<Error>(response, ct).As(AsError),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class RetrievePageErrorResponse : IErrorResponse<RetrievePageError>
{
    public static RetrievePageErrorResponse Instance { get; } = new();

    private RetrievePageErrorResponse()
    {
    }

    public Task<RetrievePageError> Map(HttpResponseMessage response, CancellationToken ct) =>
        RetrievePageError.Create(response, ct);
}
