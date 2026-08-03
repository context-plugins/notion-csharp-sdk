using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Notion.Core.ErrorResponse;
using Notion.Core.Models;
using Notion.Models;

namespace Notion.Errors;

public sealed class ListUsersError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private ListUsersError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static ListUsersError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static ListUsersError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    internal static Task<ListUsersError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 or 429 => FromJson<Error>(response, ct).As(AsError),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListUsersErrorResponse : IErrorResponse<ListUsersError>
{
    public static ListUsersErrorResponse Instance { get; } = new();

    private ListUsersErrorResponse()
    {
    }

    public Task<ListUsersError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListUsersError.Create(response, ct);
}
