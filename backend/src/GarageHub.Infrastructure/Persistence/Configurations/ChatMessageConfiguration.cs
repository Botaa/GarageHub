using GarageHub.Domain.Chat;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageHub.Infrastructure.Persistence.Configurations;

internal sealed class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.ToTable("ChatMessages");
        builder.HasKey(message => message.Id);
        builder.Property(message => message.Content).HasMaxLength(1000).IsRequired();
        builder.Property(message => message.CreatedAt).HasColumnType("timestamp with time zone");
        builder.HasOne(message => message.SenderUser).WithMany().HasForeignKey(message => message.SenderUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(message => message.CreatedAt);
        builder.HasIndex(message => message.SenderUserId);
    }
}
