using Contracts;
using Marten;
using StatsService.Models;

namespace StatsService.MessageHandlers;

public class PostCreatedHandler(IDocumentSession session)
{
    public async Task Handle(PostCreated message)
    {
        session.Events.StartStream<PostStat>(message.PostId, message);
        await session.SaveChangesAsync();
    }
}
