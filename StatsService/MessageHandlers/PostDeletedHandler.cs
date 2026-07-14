using Contracts;
using Marten;

namespace StatsService.MessageHandlers;

public class PostDeletedHandler(IDocumentSession session)
{
    public async Task Handle(PostDeleted message)
    {
        session.Events.Append(message.PostId, message);
        await session.SaveChangesAsync();
    }
}
