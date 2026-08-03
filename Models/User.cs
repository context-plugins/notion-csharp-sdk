using System;
using System.Text.Json.Serialization;
using Notion.Core.Validation;
using Notion.Core.Validation.Attributes;
using Notion.Models.Enums;

namespace Notion.Models;

/// <summary>
/// A User object represents a user in a Notion workspace. Users can be either people (human workspace members) or bots (API integrations). User objects include identifying information such as name, email, and avatar URL.
/// </summary>
public record User
{
    /// <summary>
    /// Always "user" for user objects.
    /// </summary>
    [JsonPropertyName("object")]
    public required Object2 Object { get; init; }

    /// <summary>
    /// Unique identifier for the user.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// The type of user. "person" for human workspace members, "bot" for API integrations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public Type4? Type { get; init; }

    /// <summary>
    /// Display name of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// URL of the user's avatar image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("avatar_url")]
    [Format(FormatKind.Uri)]
    public string? AvatarUrl { get; init; }

    /// <summary>
    /// Person-specific information. Only present when type is "person".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("person")]
    public Person? Person { get; init; }

    /// <summary>
    /// Bot-specific information. Only present when type is "bot".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bot")]
    public Bot? Bot { get; init; }
}
