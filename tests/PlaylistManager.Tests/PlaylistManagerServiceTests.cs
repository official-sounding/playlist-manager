using System.Diagnostics.CodeAnalysis;
using PlaylistManager.API.Models;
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
    private PlaylistManagerService svc = null!;

    [TestInitialize]
    public async Task Setup()
    {
        svc = new(new MockPlaylistRepository(), new MockVideoRepository());
        await svc.InitializeCache();
    }


    [TestMethod]
    public async Task Video_Add_Test()
    {
        var result = await svc.ApplyUpdate(1L, new PlaylistUpdateVideoAdd(103));

        Assert.AreEqual(4, result.Entries.Length);
        Assert.AreEqual(103L, result.Entries[3].Id);


        var cached = svc.GetById(1L);
        Assert.AreEqual(result, cached);
    }

    [TestMethod]
    public async Task Video_Add_Idempotent_Test()
    {
        var existing = svc.GetById(1L);
        var result = await svc.ApplyUpdate(1L, new PlaylistUpdateVideoAdd(102));

        Assert.AreEqual(3, result.Entries.Length);
        Assert.AreEqual(existing, result);

        var cached = svc.GetById(1L);
        Assert.AreEqual(existing, cached);
        Assert.AreEqual(result, cached);
    }

    [TestMethod]
    public async Task Video_Add_Allow_Dupe_Test()
    {
        var result = await svc.ApplyUpdate(1L, new PlaylistUpdateVideoAdd(102, true));

        Assert.AreEqual(4, result.Entries.Length);
        Assert.AreEqual(100L, result.Entries[0].Id);
        Assert.AreEqual(101L, result.Entries[1].Id);
        Assert.AreEqual(102L, result.Entries[2].Id);
        Assert.AreEqual(102L, result.Entries[3].Id);
    }

    [TestMethod]
    public async Task Video_Remove_Test()
    {
        var result = await svc.ApplyUpdate(1L, new PlaylistUpdateVideoRemove(101));

        Assert.AreEqual(2, result.Entries.Length);
        Assert.AreEqual(100L, result.Entries[0].Id);
        Assert.AreEqual(102L, result.Entries[1].Id);


        var cached = svc.GetById(1L);
        Assert.AreEqual(result, cached);
    }

    [TestMethod]
    public async Task Video_Reorder_Test()
    {
        var result = await svc.ApplyUpdate(2L, new PlaylistUpdateVideoMove(105, 1));

        Console.WriteLine(result.Entries.PrettyPrint());

        Assert.AreEqual(4, result.Entries.Length);
        Assert.AreEqual(104L, result.Entries[0].Id);
        Assert.AreEqual(105L, result.Entries[1].Id);
        Assert.AreEqual(102L, result.Entries[2].Id);
        Assert.AreEqual(100L, result.Entries[3].Id);

        var cached = svc.GetById(2L);
        Assert.AreEqual(result, cached);
    }
}

public static class EnumerableTestingExtensions
{

    public static string PrettyPrint<T>(this IEnumerable<T> enumerable)
    {
        var contents = string.Join(',', enumerable.Select(i => i?.ToString() ?? "<null>"));
        return $"[{contents}]";
    }
}