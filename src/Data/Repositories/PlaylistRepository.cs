using System.Collections.Immutable;
using Dapper;
using PlaylistManager.Data.Models;

namespace PlaylistManager.Data.Repositories;


public interface IPlaylistRepository
{
    Task<IEnumerable<Playlist>> GetAllAsync();
    Task<Playlist?> GetByIdAsync(int id);
    Task<Playlist> CreateAsync(PlaylistCreateRequest request);
    Task<Playlist?> UpdateEntriesAsync(int playlistId, PlaylistEntriesUpdateRequest request);

}

public class PlaylistRepository(IDbContext dbContext) : IPlaylistRepository
{
    public async Task<IEnumerable<Playlist>> GetAllAsync()
    {
        using var conn = dbContext.DbConnection;
        return (await conn.QueryAsync<Playlist, Video, Tag, PlaylistEntryDTO>(@"
        select p.*, v.*, t.*
        from playlist p
        left join playlist_entry pe on p.id = pe.playlistId
        left join video v on pe.videoId = v.id 
        left join tag_video tv on v.id = tv.videoId
        left join tag t on tv.tagId = t.id
        order by p.id, pe.entryorder", (playlist, video, tag) => new(playlist, new(video, tag))))
            .GroupBy(p => p.playlist.Id)
            .Select((grp) =>
            {
                var (playlist, _) = grp.First();
                return playlist with { Entries = VideoTagDTO.MapDTOs(grp.Select(dto => dto.vt)).ToImmutableArray() };
            });
    }

    public async Task<Playlist?> GetByIdAsync(int id)
    {
        using var conn = dbContext.DbConnection;
        return (await conn.QueryAsync<Playlist, Video, Tag, PlaylistEntryDTO>(@"
        select p.*, v.*, t.*
        from playlist p
        left join playlist_entry pe on p.id = pe.playlistId
        left join video v on pe.videoId = v.id 
        left join tag_video tv on v.id = tv.videoId
        left join tag t on tv.tagId = t.id
        where p.id = @id
        order by pe.entryorder", (playlist, video, tag) => new(playlist, new(video, tag)), new { id }))
            .GroupBy(p => p.playlist.Id)
            .Select((grp) =>
            {
                var (playlist, _) = grp.First();
                return playlist with { Entries = VideoTagDTO.MapDTOs(grp.Select(dto => dto.vt)).ToImmutableArray() };
            })
            .FirstOrDefault();
    }



    public async Task<Playlist> CreateAsync(PlaylistCreateRequest request)
    {
        using var conn = dbContext.DbConnection;
        return await conn.QueryFirstAsync<Playlist>(@"
            INSERT INTO playlist (title) 
            VALUES (@title)
            RETURNING *
        ", request);
    }

    public async Task<Playlist?> UpdateEntriesAsync(int playlistId, PlaylistEntriesUpdateRequest request)
    {
        using var conn = dbContext.DbConnection;
        conn.Open();
        using var transaction = conn.BeginTransaction();

        try
        {

            var tasks = new List<Task>();

            if (request?.ToAdd?.Count > 0)
            {
                tasks.Add(conn.ExecuteAsync(@"
            INSERT INTO playlist_entry(playlistId, videoId, entryorder)
            VALUES (@playlistId, @videoId, @entryorder)
        ", request.ToAdd.Select(pe => new { playlistId, pe.VideoId, pe.Entryorder }), transaction: transaction));
            }

            if (request?.ToRemove?.Count > 0)
            {
                tasks.Add(conn.ExecuteAsync(@"
            DELETE FROM playlist_entry WHERE playlistId = @playlistId and videoId = @videoId
        ", request.ToRemove.Select(videoId => new { playlistId, videoId }), transaction: transaction));
            }

            if (request?.ToUpdate?.Count > 0)
            {
                tasks.Add(conn.ExecuteAsync(@"
            UPDATE playlist_entry SET entryorder = @entryorder
            WHERE playlistId = @playlistId and videoId = @videoId 
        ", request.ToUpdate.Select(pe => new { playlistId, pe.VideoId, pe.Entryorder }), transaction: transaction));
            }

            await Task.WhenAll(tasks);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }

        return await GetByIdAsync(playlistId);
    }
}

public record PlaylistEntryDTO(Playlist playlist, VideoTagDTO vt);