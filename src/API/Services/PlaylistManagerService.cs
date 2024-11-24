using System.Collections.Immutable;
using PlaylistManager.API.Models;
using PlaylistManager.Data.Models;
using PlaylistManager.Data.Repositories;

namespace PlaylistManager.API.Services;

public class PlaylistManagerService(IPlaylistRepository playlistRepository, IVideoRepository videoRepository)
{

    private Dictionary<int, Playlist> PlaylistCache = [];

    public async Task InitializeCache()
    {
        PlaylistCache = (await playlistRepository.GetAllAsync()).ToDictionary(p => p.Id);
    }

    public Playlist? GetById(int playlistId)
    {
        return PlaylistCache.GetValueOrDefault(playlistId, null!);
    }

    public async Task<Playlist> ApplyUpdate(int playlistId, IPlaylistUpdateRequest playlistUpdate)
    {
        if (!PlaylistCache.TryGetValue(playlistId, out var playlist))
        {
            throw new ArgumentException("Playlist not found", nameof(playlistId));
        }

        var result = await (playlistUpdate switch
        {
            PlaylistUpdateVideoAdd add => AddVideo(playlist, add),
            PlaylistUpdateVideoRemove rm => RemoveVideo(playlist, rm),
            PlaylistUpdateVideoMove mv => Task.FromResult(MoveVideo(playlist, mv)),
            _ => throw new ArgumentException("Bad playlist update type", nameof(playlistUpdate))
        });

        PlaylistCache[playlist.Id] = result;
        return result;
    }

    private async Task<Playlist> AddVideo(Playlist playlist, PlaylistUpdateVideoAdd videoAdd)
    {
        var video = await videoRepository.GetByIdAsync(videoAdd.AddedVideoId) ?? throw new ArgumentException("videoID is invalide", nameof(videoAdd));
        return playlist with { Entries = [.. playlist.Entries ?? [], video] };
    }

    private async Task<Playlist> RemoveVideo(Playlist playlist, PlaylistUpdateVideoRemove videoRemove)
    {
        var video = await videoRepository.GetByIdAsync(videoRemove.RemovedVideoId) ?? throw new ArgumentException("videoID is invalide", nameof(videoRemove));

        return playlist with { Entries = playlist.Entries?.Where(e => e.Id != video.Id).ToImmutableArray() ?? [] };
    }

    private Playlist MoveVideo(Playlist playlist, PlaylistUpdateVideoMove videoMove)
    {
        var video = playlist.Entries?.FirstOrDefault(e => e.Id == videoMove.MovedVideoId) ?? throw new ArgumentException("videoId is invalid", nameof(videoMove));

        ImmutableArray<Video> newEntries = [
            ..(playlist.Entries ??[]).Where(e => e.Id != videoMove.MovedVideoId).Take(videoMove.Position),
            video,
            ..(playlist.Entries ??[]).Where(e => e.Id != videoMove.MovedVideoId).Skip(videoMove.Position)
            ];

        return playlist;
    }
}

