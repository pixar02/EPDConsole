using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Chipsoft.Assignments.EDPConsole.Application.Business.Commands.Appointment;
using Chipsoft.Assignments.EPDConsole.Domain;
using JetBrains.Annotations;
using Moq;

namespace Chipsoft.Assignments.EPDConsole.Test.UnitTests.Commands.Appointment;

[TestSubject(typeof(CreateAppointmentCommandHandler))]
public class CreateAppointmentCommandHandlerTests
{
    private readonly Mock<IAppointmentRepository> _appointmentRepoMock;
    private readonly Mock<IDoctorRepository> _doctorRepoMock;
    private readonly Mock<IPatientRepository> _patientRepoMock;
    private readonly CreateAppointmentCommandHandler _handler;

    public CreateAppointmentCommandHandlerTests()
    {
        _appointmentRepoMock = new Mock<IAppointmentRepository>();
        _doctorRepoMock = new Mock<IDoctorRepository>();
        _patientRepoMock = new Mock<IPatientRepository>();
        _handler = new CreateAppointmentCommandHandler(
            _appointmentRepoMock.Object,
            _doctorRepoMock.Object,
            _patientRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenDoctorAndPatientExist()
    {
        // Arrange
        var doctor = new Doctor { Id = 1 };
        var patient = new Domain.Patient { Id = 1 };
        var date = DateTime.UtcNow.AddDays(1);
        var command = new CreateAppointmentCommand(patient.Id, doctor.Id, date);

        _doctorRepoMock.Setup(x => x.FindById(command.DoctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _patientRepoMock.Setup(x => x.FindById(command.PatientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(patient);

        _appointmentRepoMock.Setup(x => x.Create(It.IsAny<Domain.Appointment>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Domain.Appointment(doctor, patient, date));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.Succeeded);
        Assert.NotNull(result.Data);
        Assert.Equal(command.DoctorId, result.Data.Doctor.Id);
        Assert.Equal(command.PatientId, result.Data.Patient.Id);

        _appointmentRepoMock.Verify(x => x.Create(It.IsAny<Domain.Appointment>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailed_WhenDoctorNotFound()
    {
        // Arrange
        var command = new CreateAppointmentCommand(1, 1, DateTime.UtcNow.AddDays(1));

        _doctorRepoMock.Setup(x => x.FindById(command.DoctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Doctor)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.Succeeded);
        Assert.NotEmpty(result.Messages);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailed_WhenPatientNotFound()
    {
        // Arrange
        var doctor = new Doctor { Id = 1 };
        var command = new CreateAppointmentCommand(1, doctor.Id, DateTime.UtcNow.AddDays(1));

        _doctorRepoMock.Setup(x => x.FindById(command.DoctorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(doctor);

        _patientRepoMock.Setup(x => x.FindById(command.PatientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Domain.Patient)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.Succeeded);
        Assert.NotEmpty(result.Messages);
    }
}