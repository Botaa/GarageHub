using GarageHub.Application.Appointments;
using GarageHub.Domain.Appointments;
using Microsoft.EntityFrameworkCore;

namespace GarageHub.Infrastructure.Persistence.Repositories;

internal sealed class AppointmentRepository(GarageHubDbContext dbContext) : IAppointmentRepository
{
    public async Task<(IReadOnlyList<Appointment> Items, int TotalCount)> GetPageAsync(
        int page,
        int pageSize,
        DateTime? from,
        DateTime? until,
        AppointmentStatus? status,
        Guid? customerId,
        Guid? vehicleId,
        CancellationToken cancellationToken)
    {
        IQueryable<Appointment> query = dbContext.Appointments
            .AsNoTracking()
            .Include(appointment => appointment.Customer)
            .Include(appointment => appointment.Vehicle)
            .Include(appointment => appointment.CreatedByUser);

        if (from.HasValue) query = query.Where(appointment => appointment.ScheduledStart >= from.Value);
        if (until.HasValue) query = query.Where(appointment => appointment.ScheduledStart < until.Value);
        if (status.HasValue) query = query.Where(appointment => appointment.Status == status.Value);
        if (customerId.HasValue) query = query.Where(appointment => appointment.CustomerId == customerId.Value);
        if (vehicleId.HasValue) query = query.Where(appointment => appointment.VehicleId == vehicleId.Value);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(appointment => appointment.ScheduledStart)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return (items, totalCount);
    }

    public Task<Appointment?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Appointments
            .Include(appointment => appointment.Customer)
            .Include(appointment => appointment.Vehicle)
            .Include(appointment => appointment.CreatedByUser)
            .SingleOrDefaultAsync(appointment => appointment.Id == id, cancellationToken);

    public async Task AddAsync(Appointment appointment, CancellationToken cancellationToken)
    {
        await dbContext.Appointments.AddAsync(appointment, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
