namespace PlaylistManager.API.Models;

public record QueueStatus(QueueEntry job, List<string> statusUpdates);
