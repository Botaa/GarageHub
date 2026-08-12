using GarageHub.Application.Chat;
using GarageHub.Domain.Chat;
using Microsoft.EntityFrameworkCore;

namespace GarageHub.Infrastructure.Persistence.Repositories;

internal sealed class ChatRepository(GarageHubDbContext dbContext) : IChatRepository
{
    public async Task<IReadOnlyList<ChatMessage>> GetRecentAsync(int take, CancellationToken cancellationToken)
    {
        var messages = await dbContext.ChatMessages.AsNoTracking()
            .Include(message => message.SenderUser)
            .OrderByDescending(message => message.CreatedAt)
            .Take(take)
            .ToArrayAsync(cancellationToken);
        return messages.OrderBy(message => message.CreatedAt).ToArray();
    }

    public Task AddAsync(ChatMessage message, CancellationToken cancellationToken) =>
        dbContext.ChatMessages.AddAsync(message, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken) => dbContext.SaveChangesAsync(cancellationToken);
}
