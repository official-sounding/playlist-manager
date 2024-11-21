namespace PlaylistManager.API.Models;

public record DownloadRequest(string url, IEnumerable<string>? tags = null) : IVideoJobDetails { public string JobType => "Download Request"; }
