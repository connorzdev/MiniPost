using Contracts;
using Shared;

namespace StatsService.Models;

public class PostStat
{
    public Guid Id { get; private set; }

    public PostStatus Status { get; private set; }
    public DateTime CreatedOn { get; private set; }
    public DateTime UpdatedOn { get; private set; }
    public DateTime DeletedOn { get; private set; }

    public static PostStat Create(PostCreated @event)
    {
        return new PostStat
        {
            Id = @event.PostId,
            CreatedOn = @event.Created,
            Status = PostStatus.New,
        };
    }

    public static PostStat Apply(PostStat current, PostUpdated @event)
    {
        current.UpdatedOn = @event.UpdatedAt;
        current.Status = PostStatus.Updated;
        return current;
    }

    public static PostStat Apply(PostStat current, PostDeleted @event)
    {
        current.DeletedOn = DateTime.UtcNow;
        current.Status = PostStatus.Deleted;
        return current;
    }
}

public enum PostStatus
{
    New,
    Updated,
    Deleted,
    Archived,
}
