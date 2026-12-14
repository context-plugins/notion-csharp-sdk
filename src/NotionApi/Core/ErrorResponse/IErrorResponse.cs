using System.Threading;
using System.Threading.Tasks;
using NotionApi.Core.Models;

namespace NotionApi.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
