using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Notion.Core.ErrorResponse;
using Notion.Core.Models;
using Notion.Models;

namespace Notion.Errors;

public sealed class RetrievePagePropertyError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private RetrievePagePropertyError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static RetrievePagePropertyError AsError(Error value) =>
        new(Optional<Error>.Some(value), default);

    private static RetrievePagePropertyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    internal static Task<RetrievePagePropertyError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 or 404 or 429 => FromJson<Error>(response, ct).As(AsError),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class RetrievePagePropertyErrorResponse : IErrorResponse<RetrievePagePropertyError>
{
    public static RetrievePagePropertyErrorResponse Instance { get; } = new();

    private RetrievePagePropertyErrorResponse()
    {
    }

    public Task<RetrievePagePropertyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        RetrievePagePropertyError.Create(response, ct);
}
