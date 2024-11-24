using System.Diagnostics.CodeAnalysis;
using PlaylistManager.API.Services;
using PlaylistManager.Data.Models;
using PlaylistManager.Data.Repositories;

namespace PlaylistManager.Tests;

class MockVideoRepository : IVideoRepository
{
    public Task<Video> AddAsync(VideoCreateRequest request)
    {
        throw new NotImplementedException();
    }

    public Task AddTagAsync(long videoId, long tagId)
    {
        throw new NotImplementedException();
    }

    public Task<Video?> DeleteByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Video>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Video?> GetByIdAsync(long id)
    {
        return Task.FromResult(id switch
        {
            100L => new Video(100L, "abc100", "abc100.mp4", "", DateTime.UtcNow, "", 101, null, Service.YouTube),
            101L => new Video(101L, "abc101", "abc100.mp4", "", DateTime.UtcNow, "", 101, null, Service.YouTube),
            102L => new Video(102L, "abc102", "abc100.mp4", "", DateTime.UtcNow, "", 101, null, Service.YouTube),
            103L => new Video(103L, "abc103", "abc100.mp4", "", DateTime.UtcNow, "", 101, null, Service.YouTube),
            104L => new Video(104L, "abc104", "abc100.mp4", "", DateTime.UtcNow, "", 101, null, Service.YouTube),
            105L => new Video(105L, "abc105", "abc100.mp4", "", DateTime.UtcNow, "", 101, null, Service.YouTube),
            _ => null
        });
    }

    public Task<Video?> GetByYTIdAsync(string ytId)
    {
        throw new NotImplementedException();
    }

    public Task RemoveTagAsync(long videoId, long tagId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Video>> SearchAsync(string term)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Video video)
    {
        throw new NotImplementedException();
    }
}


class MockPlaylistRepository : IPlaylistRepository
{
    public Task<Playlist> CreateAsync(PlaylistCreateRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Playlist>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<Playlist>>([
            new Playlist(1, "Playlist 1", DateTime.UtcNow, [
                new Video(100L, "abc100", "abc100.mp4", "", DateTime.UtcNow, "", 101, null, Service.YouTube),
                new Video(101L, "abc101", "abc100.mp4", "", DateTime.UtcNow, "", 101, null, Service.YouTube),
                new Video(102L, "abc102", "abc100.mp4", "", DateTime.UtcNow, "", 101, null, Service.YouTube),
            ]),
            new Playlist(2, "Playlist 2", DateTime.UtcNow, [
                new Video(104L, "abc104", "abc100.mp4", "", DateTime.UtcNow, "", 101, null, Service.YouTube),
                new Video(102L, "abc102", "abc100.mp4", "", DateTime.UtcNow, "", 101, null, Service.YouTube),
                new Video(105L, "abc105", "abc100.mp4", "", DateTime.UtcNow, "", 101, null, Service.YouTube),
                new Video(100L, "abc100", "abc100.mp4", "", DateTime.UtcNow, "", 101, null, Service.YouTube),
            ]),
            new Playlist(3, "Playlist 2", DateTime.UtcNow, [
            ]),
        ]);
    }

    public Task<Playlist?> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Playlist?> UpdateEntriesAsync(int playlistId, PlaylistEntriesUpdateRequest request)
    {
        throw new NotImplementedException();
    }
}

[TestClass]
public class PlaylistManagerServiceTests
{
    [MaybeNull]
    private PlaylistManagerService svc;

    [TestInitialize]
    public void Setup()
    {
        svc = new(new MockPlaylistRepository(), new MockVideoRepository());
    }


    [TestMethod]
    public void Video_Add_Tests()
    {

    }

}