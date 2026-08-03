using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Notion.Core.ErrorResponse;
using Notion.Core.Models;
using Notion.Models;

namespace Notion.Errors;

public sealed class RetrieveBotUserError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private RetrieveBotUserError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static RetrieveBotUserError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static RetrieveBotUserError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    internal static Task<RetrieveBotUserError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 or 429 => FromJson<Error>(response, ct).As(AsError),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class RetrieveBotUserErrorResponse : IErrorResponse<RetrieveBotUserError>
{
    public static RetrieveBotUserErrorResponse Instance { get; } = new();

    private RetrieveBotUserErrorResponse()
    {
    }

    public Task<RetrieveBotUserError> Map(HttpResponseMessage response, CancellationToken ct) =>
        RetrieveBotUserError.Create(response, ct);
}
