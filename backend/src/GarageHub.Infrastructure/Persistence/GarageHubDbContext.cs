using GarageHub.Domain.Customers;
using GarageHub.Domain.Vehicles;
using GarageHub.Domain.Users;
using GarageHub.Domain.Appointments;
using GarageHub.Domain.WorkOrders;
using GarageHub.Domain.Notifications;
using GarageHub.Domain.Inventory;
using GarageHub.Domain.Invoices;
using GarageHub.Domain.Chat;
using Microsoft.EntityFrameworkCore;

namespace GarageHub.Infrastructure.Persistence;

public sealed class GarageHubDbContext(DbContextOptions<GarageHubDbContext> options)
    : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
    public DbSet<WorkOrderStatusHistory> WorkOrderStatusHistory => Set<WorkOrderStatusHistory>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<WorkOrderItem> WorkOrderItems => Set<WorkOrderItem>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GarageHubDbContext).Assembly);
    }
}
