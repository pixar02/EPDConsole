using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Results;
using Chipsoft.Assignments.EPDConsole.Enum;
using MediatR;

namespace Chipsoft.Assignments.EDPConsole.Application.Business.Commands.Appointment;

public class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand,
    Result<EPDConsole.Domain.Appointment>>
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IPatientRepository _patientRepository;

    public CreateAppointmentCommandHandler(IAppointmentRepository appointmentRepository,
        IDoctorRepository doctorRepository, IPatientRepository patientRepository)
    {
        _appointmentRepository = appointmentRepository;
        _doctorRepository = doctorRepository;
        _patientRepository = patientRepository;
    }

    public async Task<Result<EPDConsole.Domain.Appointment>> Handle(CreateAppointmentCommand request,
        CancellationToken cancellationToken)
    {
        var doc = await _doctorRepository.FindById(request.DoctorId, cancellationToken);
        if (doc is null)
        {
            return await Result<EPDConsole.Domain.Appointment>.FailedAsync("Doctor not found", Reason.NotFound);
        }

        var patient = await _patientRepository.FindById(request.PatientId, cancellationToken);
        if (patient is null)
        {
            return await Result<EPDConsole.Domain.Appointment>.FailedAsync("Patient not found", Reason.NotFound);
        }

        var appointment = new EPDConsole.Domain.Appointment(doc, patient, request.AppointmentDate);

        await _appointmentRepository.Create(appointment, cancellationToken);

        return await Result<EPDConsole.Domain.Appointment>.SuccessAsync(appointment);
    }
}