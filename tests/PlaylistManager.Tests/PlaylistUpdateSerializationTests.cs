using System.Text.Json;
using System.Text.Json.Serialization;
using PlaylistManager.Data.Models;

namespace PlaylistManager.Tests;

[TestClass]
public class PlaylistUpdateSerializationTests
{

    [TestMethod]
    public void Playlist_Add_Tests()
    {
        var obj = new TestObj() { Request = new PlaylistUpdateVideoAdd(101L) };
        var opts = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            WriteIndented = true
        };

        var str = JsonSerializer.Serialize(obj, opts);

        Assert.IsTrue(str.Contains(@"""action"": ""VideoAdd"""));

        var result = JsonSerializer.Deserialize<TestObj>(str, opts);

        Assert.IsInstanceOfType<PlaylistUpdateVideoAdd>(result?.Request);
        Assert.AreEqual(101L, (result.Request as PlaylistUpdateVideoAdd)?.VideoId);
    }
}

public class TestObj
{
    [JsonConverter(typeof(PlaylistUpdateConverter))]
    public required IPlaylistUpdateRequest Request { get; set; }
}