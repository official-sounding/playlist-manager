
using PlaylistManager.API.Models;
using PlaylistManager.API.Services;
using PlaylistManager.Data.Models;
using PlaylistManager.Data.Repositories;

namespace PlaylistManager.API.BackgroundServices;

public class VideoJobProcessingService(ILogger<VideoJobProcessingService> logger, IVideoJobQueue queue, VideoService videoService, ITagRepository tagRepository) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Queue Process Started");
        await Task.Yield();
        foreach (var queueItem in queue.ConsumeBlocking(stoppingToken))
        {

            logger.LogInformation("Starting Video Job {queueItem}", queueItem);
            try
            {
                await RunQueueItem(queueItem, stoppingToken);
                queue.TryMarkComplete(queueItem.Id, JobStatus.Success, out var success);
                logger.LogInformation("Video Job {queueItem} completed successfully", success);
                queue.CleanupOldJobs();
            }
            catch (Exception e)
            {

                queue.TryMarkComplete(queueItem.Id, JobStatus.Error, out var err);
                logger.LogError(e, "Video Job {err} failed to process", err);
            }
        }
        logger.LogInformation("Queue Process Exiting");
    }

    private async Task RunQueueItem(QueueEntry item, CancellationToken ct)
    {

        await (item.Details switch
        {
            DownloadRequest dlreq => DownloadVideo(item, dlreq, ct),
            ImportRequest imreq => ImportFiles(item, imreq, ct),
            _ => Task.CompletedTask
        });
    }

    private async Task ImportFiles(QueueEntry item, ImportRequest req, CancellationToken ct)
    {
        var tagTasks = req.Tags?
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => tagRepository.CreateAsync(new(t.Trim())))
        ?? Enumerable.Empty<Task<Tag>>();

        var tags = await Task.WhenAll(tagTasks);


        foreach (var file in req.Filenames)
        {
            var success = await videoService.EnrichVideoAsync(file, tags, ct);
            queue.UpdateJob(item.Id, $"{file} enrich result: {success}");
        }
    }

    private async Task DownloadVideo(QueueEntry item, DownloadRequest req, CancellationToken ct)
    {
        var tags = await Task.WhenAll(req.Tags?.Select(t => tagRepository.CreateAsync(new(t))) ?? Enumerable.Empty<Task<Tag>>());

        var outputHandler = (string output) => queue.UpdateJob(item.Id, output);
        await videoService.DownloadVideoAsync(req.Url, tags, outputHandler, ct);
    }
}
