using System.Text;

namespace PlaylistManager.Data.Models;

public class Playlist
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public List<Video> Entries { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public const string M3U_NEWLINE = "\r\n";

    public string ToM3U()
    {
        var sb = new StringBuilder();
        sb.Append("#EXTM3U");
        sb.Append(M3U_NEWLINE);

        foreach (var video in Entries)
        {
            sb.Append($"#EXTINF:{video.Duration},{video.Title}{M3U_NEWLINE}{video.Filename}{M3U_NEWLINE}");
        }

        return sb.ToString();
    }
}

public record PlaylistCreateRequest(string Title);
public record PlaylistEntryChangeRequest(long VideoId, int Entryorder);

public record PlaylistEntriesUpdateRequest(List<PlaylistEntryChangeRequest> ToAdd, List<long> ToRemove, List<PlaylistEntryChangeRequest> ToUpdate);
