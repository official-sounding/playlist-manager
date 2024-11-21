namespace PlaylistManager.API.Models;

public record ImportRequest(IEnumerable<string> filenames, IEnumerable<string>? tags = null) : IVideoJobDetails { public string JobType => "Import Request"; }
