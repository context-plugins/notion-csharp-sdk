using NotionApi.Core;
using NotionApi.Core.Authentication;
using NotionApi.Core.Authentication.Bearer;

namespace NotionApi;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }

    public AuthSchemes(NotionApiClientOptions options)
    {
        BearerAuth =
            BearerAuthScheme.Create(
                "BearerAuth",
                options.BearerAuthProvider,
                options.BearerAuth ?? EnvironmentVariables.Get("NOTION_API_BEARER_AUTH"));
    }
}
