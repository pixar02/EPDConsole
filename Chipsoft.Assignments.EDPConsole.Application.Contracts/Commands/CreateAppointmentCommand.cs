using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using Chipsoft.Assignments.EPDConsole.Domain;
using MediatR;

namespace Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;

public class CreateAppointmentCommand : IRequest<Result<Appointment>>
{
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime AppointmentDate { get; set; }

    public CreateAppointmentCommand(int patientId, int doctorId, DateTime appointmentDate)
    {
        AppointmentDate = appointmentDate;
        DoctorId = doctorId;
        PatientId = patientId;
    }
}