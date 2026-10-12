using System.Threading.Tasks;
using NotionApi.Core.ErrorResponse;
using NotionApi.Core.Models;
using NotionApi.Models;

namespace NotionApi.Errors;

public sealed class AppendBlockChildrenError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private AppendBlockChildrenError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static AppendBlockChildrenError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static AppendBlockChildrenError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    private static Task<AppendBlockChildrenError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 404 or 429 => response.Json<Error>().As(AsError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AppendBlockChildrenError> Response { get; } = new(Create);
}
