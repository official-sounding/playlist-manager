namespace PlaylistManager.API.Models;

public record QueueStatusResponse(QueueEntry Job, List<string> StatusUpdates);
