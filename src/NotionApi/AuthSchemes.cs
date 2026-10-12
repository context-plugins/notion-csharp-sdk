using NotionApi.Core.Authentication;
using NotionApi.Core.Authentication.Bearer;

namespace NotionApi;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }

    public AuthSchemes(NotionApiClientOptions options)
    {
        BearerAuth = BearerAuthScheme.Create(options.BearerAuth);
    }
}
