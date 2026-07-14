using Contracts;
using Marten.Events.Projections;
using Shared;
using StatsService.Models;

namespace StatsService.Projection;

public partial class DailyPostActivatedProjection
    : MultiStreamProjection<DailyPostActivated, string>
{
    public DailyPostActivatedProjection()
    {
        Identity<PostCreated>(e => BuildId(e.Created, e.Category));
        Identity<PostUpdated>(e => BuildId(e.UpdatedAt, e.Category));
    }

    private static string BuildId(DateTime date, PostCategory category) =>
        $"{date:dd/MM/yyyy}|{category}";

    public DailyPostActivated Create(PostCreated @event)
    {
        return new DailyPostActivated
        {
            Id = BuildId(@event.Created, @event.Category),
            Date = DateOnly.FromDateTime(@event.Created),
            Category = @event.Category,
            ActivatedCount = 1,
        };
    }

    public DailyPostActivated Create(PostUpdated @event)
    {
        return new DailyPostActivated
        {
            Id = BuildId(@event.UpdatedAt, @event.Category),
            Date = DateOnly.FromDateTime(@event.UpdatedAt),
            Category = @event.Category,
            ActivatedCount = 1,
        };
    }

    public void Apply(PostCreated @event, DailyPostActivated view)
    {
        view.ActivatedCount += 1;
    }

    public void Apply(PostUpdated @event, DailyPostActivated view)
    {
        view.ActivatedCount += 1;
    }
}
