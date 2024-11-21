using System.Collections.Immutable;

namespace PlaylistManager.Data.Models;

public enum Service
{
    Unknown = 0,
    YouTube = 1,
    Vimeo = 2

}

//(System.Int64 id, System.String videoId, System.String filename, System.String title, System.String createdAt, System.String artist, System.Int64 duration, System.String uploadedAt)
public record Video(long Id, string VideoId, string Filename, string Title, DateTime CreatedAt, string Artist, long Duration, DateTime? UploadedAt, Service Service, ImmutableArray<Tag>? Tags = null)
{
    private Video() : this(default, string.Empty, string.Empty, string.Empty, default, string.Empty, default, default, default) { }
    public string VideoUrl => Service switch
    {
        Service.YouTube => $"https://youtu.be/{VideoId}",
        Service.Vimeo => $"https://vimeo.com/{VideoId}",
        _ => string.Empty
    };

    public string ThumbnailUrl => Service switch
    {
        Service.YouTube => $"https://img.youtube.com/vi/{VideoId}/default.jpg",
        // Service.Vimeo => $"https://vumbnail.com/{videoId}",
        _ => string.Empty
    };
}

public record VideoCreateRequest(string VideoId, string Filename, string Title, string Artist, float? Duration, DateTime? UploadedAt, Service Service, IEnumerable<Tag>? Tags = null);