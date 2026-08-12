using GarageHub.Domain.Chat;

namespace GarageHub.Application.Chat;

public interface IChatRepository
{
    Task<IReadOnlyList<ChatMessage>> GetRecentAsync(int take, CancellationToken cancellationToken);
    Task AddAsync(ChatMessage message, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
