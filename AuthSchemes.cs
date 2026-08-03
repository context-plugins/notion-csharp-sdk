using Notion.Core.Authentication;
using Notion.Core.Authentication.Bearer;

namespace Notion;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }

    public AuthSchemes(NotionClientOptions options)
    {
        BearerAuth = BearerAuthScheme.Create(options.BearerAuth);
    }
}
