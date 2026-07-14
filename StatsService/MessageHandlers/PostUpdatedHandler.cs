using Contracts;
using Marten;

namespace StatsService.MessageHandlers;

public class PostUpdatedHandler(IDocumentSession session)
{
    public async Task Handle(PostUpdated message)
    {
        session.Events.Append(message.PostId, message);
        await session.SaveChangesAsync();
    }
}
