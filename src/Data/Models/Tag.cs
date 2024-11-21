namespace PlaylistManager.Data.Models;

public record Tag(long Id, string Title, string CreatedAt);

public record TagCreateRequest(string Title);