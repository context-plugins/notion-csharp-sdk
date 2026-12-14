namespace NotionApi.Servers;

public enum ServerEnvironment
{
    /// <summary>
    /// Notion API Production Server
    /// </summary>
    Production,
}

public static class ServerEnvironmentExtensions
{
    extension(ServerEnvironment)
    {
        public static ServerEnvironment Default() => ServerEnvironment.Production;
    }
}
