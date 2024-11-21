namespace PlaylistManager.API.Models;

public record QueueEntry(Guid Id, IVideoJobDetails Details, JobStatus Status, DateTime QueueTime, DateTime? StartTime = null, DateTime? EndTime = null)
{
    public override string ToString()
    {
        return $"{{ id={Id} status={Status} type={Details?.GetType()} }}";
    }
}
