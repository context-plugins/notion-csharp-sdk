using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Notion.Core.ErrorResponse;
using Notion.Core.Models;
using Notion.Models;

namespace Notion.Errors;

public sealed class ListCommentsError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private ListCommentsError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static ListCommentsError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static ListCommentsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    internal static Task<ListCommentsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 or 404 or 429 => FromJson<Error>(response, ct).As(AsError),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCommentsErrorResponse : IErrorResponse<ListCommentsError>
{
    public static ListCommentsErrorResponse Instance { get; } = new();

    private ListCommentsErrorResponse()
    {
    }

    public Task<ListCommentsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListCommentsError.Create(response, ct);
}
