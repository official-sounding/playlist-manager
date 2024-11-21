namespace PlaylistManager.API.Models;

public record QueueEntry(Guid id, IVideoJobDetails details, JobStatus status, DateTime queueTime, DateTime? startTime = null, DateTime? endTime = null)
{
    public override string ToString()
    {
        return $"{{ id={id} status={status} type={details?.GetType()} }}";
    }
}
