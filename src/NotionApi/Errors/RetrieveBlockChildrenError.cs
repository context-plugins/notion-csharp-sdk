using System.Threading.Tasks;
using NotionApi.Core.ErrorResponse;
using NotionApi.Core.Models;
using NotionApi.Models;

namespace NotionApi.Errors;

public sealed class RetrieveBlockChildrenError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private RetrieveBlockChildrenError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static RetrieveBlockChildrenError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static RetrieveBlockChildrenError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetError(out Error value) => _errorValue.TryGetValue(out value);

    private static Task<RetrieveBlockChildrenError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 404 or 429 => response.Json<Error>().As(AsError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveBlockChildrenError> Response { get; } = new(Create);
}
