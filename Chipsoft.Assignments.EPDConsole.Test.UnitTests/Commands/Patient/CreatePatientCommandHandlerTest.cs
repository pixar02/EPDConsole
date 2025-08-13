using Chipsoft.Assignements.EDPConsole.Application.Contracts.Commands;
using Chipsoft.Assignements.EDPConsole.Application.Contracts.Repositories;
using Chipsoft.Assignments.EDPConsole.Application.Business.Commands.Patient;
using Chipsoft.Assignments.EPDConsole.Enum;
using JetBrains.Annotations;
using Moq;

namespace Chipsoft.Assignments.EPDConsole.Test.UnitTests.Commands.Patient;

[TestSubject(typeof(CreatePatientCommandHandler))]
public class CreatePatientCommandHandlerTests
{
    private readonly Mock<IPatientRepository> _patientRepoMock;
    private readonly CreatePatientCommandHandler _handler;

    public CreatePatientCommandHandlerTests()
    {
        _patientRepoMock = new Mock<IPatientRepository>();
        _handler = new CreatePatientCommandHandler(_patientRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenPatientIsCreated()
    {
        // Arrange
        var command = new CreatePatientCommand
        {
            FirstName = "John",
            LastName = "Doe",
            DateOfBirth = new DateOnly(1990, 1, 1),
            IDNumber = "123456789",
            BloodType = BloodType.O,
            IsPositive = true,
            Email = "john.doe@example.com",
            Street = "Main Street",
            HouseNumber = 42,
            City = "Metropolis"
        };

        _patientRepoMock.Setup(x => x.Create(It.IsAny<Domain.Patient>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Domain.Patient
            {
                Id = 5,
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateOnly(1990, 1, 1),
                IDNumber = "123456789",
                BloodType = BloodType.O,
                IsPositive = true,
                Email = "john.doe@example.com",
                Street = "Main Street",
                HouseNumber = 42,
                City = "Metropolis"
            });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.Succeeded);
        Assert.NotNull(result.Data);
        Assert.Equal(command.FirstName, result.Data.FirstName);
        Assert.Equal(command.LastName, result.Data.LastName);
        Assert.Equal(command.DateOfBirth, result.Data.DateOfBirth);
        Assert.Equal(command.IDNumber, result.Data.IDNumber);
        Assert.Equal(command.BloodType, result.Data.BloodType);
        Assert.Equal(command.IsPositive, result.Data.IsPositive);
        Assert.Equal(command.Email, result.Data.Email);
        Assert.Equal(command.Street, result.Data.Street);
        Assert.Equal(command.HouseNumber, result.Data.HouseNumber);
        Assert.Equal(command.City, result.Data.City);

        _patientRepoMock.VerifyAll();
    }
}