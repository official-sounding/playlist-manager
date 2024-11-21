namespace PlaylistManager.API.Models;

public record QueueLog(Guid Id, JobStatus Status, DateTime Date, string Entry);