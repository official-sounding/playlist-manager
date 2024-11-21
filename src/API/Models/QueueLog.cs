namespace PlaylistManager.API.Models;

public record QueueLog(Guid id, JobStatus status, DateTime date, string entry);