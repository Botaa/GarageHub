using GarageHub.Domain.Appointments;

namespace GarageHub.Domain.Tests;

public sealed class AppointmentTests
{
    [Fact]
    public void Create_sets_requested_status_and_normalizes_values()
    {
        var appointment = CreateAppointment();

        Assert.Equal(AppointmentStatus.Requested, appointment.Status);
        Assert.Equal("Fék ellenőrzés", appointment.ProblemDescription);
        Assert.Equal("Ügyfél megvárja", appointment.Notes);
    }

    [Fact]
    public void Requested_can_be_confirmed_then_completed()
    {
        var appointment = CreateAppointment();

        Assert.True(appointment.CanChangeStatusTo(AppointmentStatus.Confirmed));
        appointment.ChangeStatus(AppointmentStatus.Confirmed);
        Assert.True(appointment.CanChangeStatusTo(AppointmentStatus.Completed));
        appointment.ChangeStatus(AppointmentStatus.Completed);

        Assert.Equal(AppointmentStatus.Completed, appointment.Status);
        Assert.False(appointment.CanChangeStatusTo(AppointmentStatus.Cancelled));
    }

    [Fact]
    public void Create_rejects_past_appointment()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Appointment.Create(
            Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow.AddMinutes(-1),
            60, "Teszt", null, Guid.NewGuid()));
    }

    private static Appointment CreateAppointment() => Appointment.Create(
        Guid.NewGuid(),
        Guid.NewGuid(),
        DateTime.UtcNow.AddDays(1),
        60,
        " Fék ellenőrzés ",
        " Ügyfél megvárja ",
        Guid.NewGuid());
}
