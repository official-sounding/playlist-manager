using System.Collections.Immutable;
using System.Threading.Channels;
using PlaylistManager.API.Models;

namespace PlaylistManager.API.Services;

public interface IVideoJobLogStreamer
{
    Task WriteLogAsync(QueueLog log);
    Task ConsumeLogAsync(Func<QueueLog, Task> consumer, CancellationToken ct);
}
public class VideoJobLogStreamer()
{
    private ImmutableHashSet<ChannelWriter<QueueLog>> logWriters = ImmutableHashSet<ChannelWriter<QueueLog>>.Empty;
    public async Task WriteLogAsync(QueueLog log)
    {
        foreach (var writer in logWriters)
        {
            await writer.WriteAsync(log);
        }
    }

    public async Task ConsumeLogAsync(Func<QueueLog, Task> consumer, CancellationToken ct)
    {
        var channel = Channel.CreateUnbounded<QueueLog>();
        ImmutableInterlocked.Update(ref logWriters, (writers, item) => writers.Add(item), channel.Writer);

        await foreach (var item in channel.Reader.ReadAllAsync(ct))
        {
            await consumer(item);
        }

        ImmutableInterlocked.Update(ref logWriters, (writers, item) => writers.Remove(item), channel.Writer);
    }
}