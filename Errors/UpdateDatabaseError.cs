using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Notion.Core.ErrorResponse;
using Notion.Core.Models;
using Notion.Models;

namespace Notion.Errors;

public sealed class UpdateDatabaseError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private UpdateDatabaseError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static UpdateDatabaseError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static UpdateDatabaseError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    internal static Task<UpdateDatabaseError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            400 or 401 or 404 or 429 => FromJson<Error>(response, ct).As(AsError),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class UpdateDatabaseErrorResponse : IErrorResponse<UpdateDatabaseError>
{
    public static UpdateDatabaseErrorResponse Instance { get; } = new();

    private UpdateDatabaseErrorResponse()
    {
    }

    public Task<UpdateDatabaseError> Map(HttpResponseMessage response, CancellationToken ct) =>
        UpdateDatabaseError.Create(response, ct);
}
