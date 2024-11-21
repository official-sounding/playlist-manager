using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Channels;
using PlaylistManager.API.Models;

namespace PlaylistManager.API.Services;

public interface IVideoJobQueue
{
    public Guid Enqueue(IVideoJobDetails job);
    IEnumerable<QueueEntry> ConsumeBlocking(CancellationToken ct);
    public bool TryMarkComplete(Guid jobId, JobStatus status, [MaybeNullWhen(false)] out QueueEntry entry);
    public bool TryGetJob(Guid jobId, [MaybeNullWhen(false)] out QueueStatusResponse entry);
    public IEnumerable<QueueEntry> GetAll();
    public void UpdateJob(Guid jobId, string update);
    public void CleanupOldJobs();
}

public class VideoJobQueue(ILogger<VideoJobQueue> logger, TimeProvider time) : IVideoJobQueue
{
    private readonly BlockingCollection<QueueEntry> jobQueue = [];
    private readonly ConcurrentDictionary<Guid, QueueEntry> jobDict = new();
    private readonly ConcurrentDictionary<Guid, List<string>> jobDetails = new();

    public Guid Enqueue(IVideoJobDetails job)
    {
        var jobId = Guid.NewGuid();
        var queueEntry = new QueueEntry(jobId, job, JobStatus.Queued, time.GetUtcNow().UtcDateTime);

        jobDict.TryAdd(jobId, queueEntry);
        jobQueue.Add(queueEntry);

        logger.LogInformation("Job Created with id {jobId}", jobId);

        return jobId;
    }

    public IEnumerable<QueueEntry> ConsumeBlocking(CancellationToken ct)
    {
        foreach (var qe in jobQueue.GetConsumingEnumerable(ct))
        {
            var entry = qe with { Status = JobStatus.Running, StartTime = time.GetUtcNow().UtcDateTime };
            jobDict.TryUpdate(entry.Id, entry, qe);
            yield return entry;
        }
    }

    public bool TryMarkComplete(Guid jobId, JobStatus status, [MaybeNullWhen(false)] out QueueEntry entry)
    {
        if (jobDict.TryGetValue(jobId, out var job) && job != null)
        {
            entry = job;
            jobDict.TryUpdate(jobId, job with { Status = status, EndTime = time.GetUtcNow().UtcDateTime }, job);
            return true;
        }

        logger.LogWarning("Tried to complete job {jobId} but it was not found", jobId);
        entry = default;
        return false;
    }

    public IEnumerable<QueueEntry> GetAll()
    {
        return jobDict.Select(j => j.Value);
    }

    public bool TryGetJob(Guid jobId, [MaybeNullWhen(false)] out QueueStatusResponse entry)
    {
        if (jobDict.TryGetValue(jobId, out var job))
        {
            jobDetails.TryGetValue(jobId, out var details);
            entry = new(job, details ?? []);
            return true;
        }

        entry = default;
        return false;
    }

    public void CleanupOldJobs()
    {
        var jobsToRemove = new List<Guid>();
        foreach (var job in jobDict.Values)
        {
            if (job != null && (time.GetUtcNow().UtcDateTime - job.EndTime)?.TotalMinutes > 30)
            {
                jobsToRemove.Add(job.Id);
            }
        }

        logger.LogDebug("found {count} jobs to remove", jobsToRemove.Count);

        foreach (var jobId in jobsToRemove)
        {
            logger.LogDebug("removing job {jobId}", jobId);
            jobDict.TryRemove(jobId, out _);
        }
    }

    public void UpdateJob(Guid jobId, string update)
    {
        var details = jobDetails.GetOrAdd(jobId, []);
        details.Add(update);
    }
}
