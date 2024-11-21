namespace PlaylistManager.API.Models;

public record ImportRequest(IEnumerable<string> Filenames, IEnumerable<string>? Tags = null) : IVideoJobDetails
{
    public string JobType => "Import Request";
}
