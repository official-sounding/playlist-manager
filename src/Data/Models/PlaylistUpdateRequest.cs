using System.Text.Json;
using System.Text.Json.Serialization;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace PlaylistManager.Data.Models;

public enum PlaylistUpdateAction
{
    VideoAdd,
    VideoRemove,
    VideoMove
}

public interface IPlaylistUpdateRequest { PlaylistUpdateAction Action { get; } }

public record PlaylistUpdateVideoAdd(long VideoId, bool AllowDupe = false) : IPlaylistUpdateRequest
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public PlaylistUpdateAction Action => PlaylistUpdateAction.VideoAdd;
};
public record PlaylistUpdateVideoRemove(long VideoId) : IPlaylistUpdateRequest
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public PlaylistUpdateAction Action => PlaylistUpdateAction.VideoRemove;
}

public record PlaylistUpdateVideoMove(long VideoId, int Position) : IPlaylistUpdateRequest
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public PlaylistUpdateAction Action => PlaylistUpdateAction.VideoMove;
}

public class PlaylistUpdateConverter : JsonConverter<IPlaylistUpdateRequest>
{
    public override IPlaylistUpdateRequest Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {

        Utf8JsonReader readerClone = reader;
        if (readerClone.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException();
        }

        string? actionStr = null;

        while (readerClone.Read())
        {
            if (readerClone.TokenType == JsonTokenType.EndObject)
            {
                break;
            }

            if (readerClone.TokenType == JsonTokenType.PropertyName)
            {
                string? propertyName = readerClone.GetString();
                if (propertyName?.Equals("action", StringComparison.OrdinalIgnoreCase) ?? false)
                {
                    readerClone.Read();
                    if (readerClone.TokenType != JsonTokenType.String)
                        throw new JsonException();

                    actionStr = readerClone.GetString();
                    break;
                }
            }
        }

        Console.WriteLine(actionStr);

        if (!Enum.TryParse<PlaylistUpdateAction>(actionStr, true, out var updateAction))
        {
            throw new JsonException();
        }


        return updateAction switch
        {
            PlaylistUpdateAction.VideoAdd => JsonSerializer.Deserialize<PlaylistUpdateVideoAdd>(ref reader, options)!,
            PlaylistUpdateAction.VideoRemove => JsonSerializer.Deserialize<PlaylistUpdateVideoRemove>(ref reader, options)!,
            PlaylistUpdateAction.VideoMove => JsonSerializer.Deserialize<PlaylistUpdateVideoMove>(ref reader, options)!,
            _ => throw new JsonException()
        };
    }



    public override void Write(
        Utf8JsonWriter writer,
        IPlaylistUpdateRequest obj,
        JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, obj, obj.GetType(), options);
    }
}


