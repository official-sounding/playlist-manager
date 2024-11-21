namespace PlaylistManager.API.Models;

public record DownloadRequest(string Url, IEnumerable<string>? Tags = null) : IVideoJobDetails
{
    public string JobType => "Download Request";
}
