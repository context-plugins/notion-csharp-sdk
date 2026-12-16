using NotionApi.Models;

namespace NotionApi.Requests.Comments;

/// <summary>
/// The inputs of the CreateComment operation.
/// </summary>
public sealed record CreateCommentRequest
{
    /// <summary>
    /// The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.
    /// </summary>
    public string NotionVersion { get; init; } = "2022-06-28";

    public required CommentsRequest Body { get; init; }
}
