namespace PlaylistManager.API.Models;

public enum PlaylistUpdateAction
{
    VideoAdd,
    VideoRemove,
    VideoMove
}

public interface IPlaylistUpdateRequest { }

public record PlaylistUpdateVideoAdd(long AddedVideoId) : IPlaylistUpdateRequest;
public record PlaylistUpdateVideoRemove(long RemovedVideoId) : IPlaylistUpdateRequest;
public record PlaylistUpdateVideoMove(long MovedVideoId, int Position) : IPlaylistUpdateRequest;




