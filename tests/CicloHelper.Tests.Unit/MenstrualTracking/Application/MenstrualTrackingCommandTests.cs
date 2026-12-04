using CicloHelper.Application.MenstrualTracking.Commands.CreateMenstrualPeriod;
using CicloHelper.Application.MenstrualTracking.Commands.DeleteMenstrualPeriod;
using CicloHelper.Application.MenstrualTracking.Commands.UpdateMenstrualPeriod;
using CicloHelper.Application.MenstrualTracking.Queries.GetMenstrualPeriodById;
using CicloHelper.Application.MenstrualTracking.Queries.GetMenstrualPeriods;
using CicloHelper.Application.MenstrualTracking;
using CicloHelper.Domain.MenstrualTracking;
using CicloHelper.Application.Common;
using CicloHelper.Application.Authentication;
using Moq;
using FluentAssertions;
using Xunit;

namespace CicloHelper.Tests.Unit.MenstrualTracking.Application;

public class CreateMenstrualPeriodCommandHandlerTests
{
    private readonly Mock<IMenstrualPeriodRepository> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly CreateMenstrualPeriodCommandHandler _handler;
    private readonly Guid _userId = Guid.NewGuid();

    public CreateMenstrualPeriodCommandHandlerTests()
    {
        _repositoryMock = new Mock<IMenstrualPeriodRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new CreateMenstrualPeriodCommandHandler(_repositoryMock.Object, _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldCreatePeriod()
    {
        // Arrange
        var startDate = new DateOnly(2026, 1, 15);
        var endDate = new DateOnly(2026, 1, 20);
        var command = new CreateMenstrualPeriodCommand(_userId, startDate, endDate);

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<MenstrualPeriod>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().NotBeEmpty();
        result.Value.StartDate.Should().Be(startDate);
        result.Value.EndDate.Should().Be(endDate);
        result.Value.IsOngoing.Should().BeFalse();
        result.Value.DurationDays.Should().Be(6);

        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<MenstrualPeriod>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithEndDateBeforeStartDate_ShouldReturnError()
    {
        // Arrange
        var startDate = new DateOnly(2026, 1, 20);
        var endDate = new DateOnly(2026, 1, 15);
        var command = new CreateMenstrualPeriodCommand(_userId, startDate, endDate);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(MenstrualPeriodErrors.InvalidDates);
    }

    [Fact]
    public async Task Handle_WithoutEndDate_ShouldCreateOngoingPeriod()
    {
        // Arrange
        var startDate = new DateOnly(2026, 1, 15);
        var command = new CreateMenstrualPeriodCommand(_userId, startDate);

        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<MenstrualPeriod>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.IsOngoing.Should().BeTrue();
        result.Value.EndDate.Should().BeNull();
        result.Value.DurationDays.Should().BeNull();
    }
}

public class UpdateMenstrualPeriodCommandHandlerTests
{
    private readonly Mock<IMenstrualPeriodRepository> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly UpdateMenstrualPeriodCommandHandler _handler;
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _periodId = Guid.NewGuid();

    public UpdateMenstrualPeriodCommandHandlerTests()
    {
        _repositoryMock = new Mock<IMenstrualPeriodRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new UpdateMenstrualPeriodCommandHandler(_repositoryMock.Object, _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidUpdate_ShouldUpdatePeriod()
    {
        // Arrange
        var existingPeriod = new MenstrualPeriod(_userId, new DateOnly(2026, 1, 15), new DateOnly(2026, 1, 20));
        var newStartDate = new DateOnly(2026, 1, 10);
        var newEndDate = new DateOnly(2026, 1, 25);
        var command = new UpdateMenstrualPeriodCommand(_userId, existingPeriod.Id, newStartDate, newEndDate);

        _repositoryMock.Setup(r => r.GetByIdAsync(existingPeriod.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPeriod);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<MenstrualPeriod>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.StartDate.Should().Be(newStartDate);
        result.Value.EndDate.Should().Be(newEndDate);
        result.Value.DurationDays.Should().Be(16); // 10 to 25 inclusive
    }

    [Fact]
    public async Task Handle_WhenPeriodNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var command = new UpdateMenstrualPeriodCommand(_userId, _periodId, new DateOnly(2026, 1, 15));
        _repositoryMock.Setup(r => r.GetByIdAsync(_periodId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((MenstrualPeriod?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(MenstrualPeriodErrors.NotFound);
    }

    [Fact]
    public async Task Handle_WhenPeriodBelongsToAnotherUser_ShouldReturnAccessDenied()
    {
        // Arrange
        var otherUserId = Guid.NewGuid();
        var existingPeriod = new MenstrualPeriod(otherUserId, new DateOnly(2026, 1, 15), new DateOnly(2026, 1, 20));
        var command = new UpdateMenstrualPeriodCommand(_userId, existingPeriod.Id, new DateOnly(2026, 1, 10));

        _repositoryMock.Setup(r => r.GetByIdAsync(existingPeriod.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPeriod);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(MenstrualPeriodErrors.AccessDenied);
    }

    [Fact]
    public async Task Handle_FinalizeOngoingPeriod_ShouldFinalize()
    {
        // Arrange
        var existingPeriod = new MenstrualPeriod(_userId, new DateOnly(2026, 1, 15));
        var endDate = new DateOnly(2026, 1, 20);
        var command = new UpdateMenstrualPeriodCommand(_userId, existingPeriod.Id, existingPeriod.StartDate, endDate);

        _repositoryMock.Setup(r => r.GetByIdAsync(existingPeriod.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPeriod);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<MenstrualPeriod>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.EndDate.Should().Be(endDate);
        result.Value.IsOngoing.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ReopenPeriod_ShouldRemoveEndDate()
    {
        // Arrange
        var existingPeriod = new MenstrualPeriod(_userId, new DateOnly(2026, 1, 15), new DateOnly(2026, 1, 20));
        var command = new UpdateMenstrualPeriodCommand(_userId, existingPeriod.Id, existingPeriod.StartDate, null);

        _repositoryMock.Setup(r => r.GetByIdAsync(existingPeriod.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPeriod);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<MenstrualPeriod>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.EndDate.Should().BeNull();
        result.Value.IsOngoing.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ReopenAlreadyOngoing_ShouldReturnError()
    {
        // Arrange
        var existingPeriod = new MenstrualPeriod(_userId, new DateOnly(2026, 1, 15));
        var command = new UpdateMenstrualPeriodCommand(_userId, existingPeriod.Id, existingPeriod.StartDate, null);

        _repositoryMock.Setup(r => r.GetByIdAsync(existingPeriod.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPeriod);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("MENSTRUAL_PERIOD.INVALID_DATES");
    }
}

public class DeleteMenstrualPeriodCommandHandlerTests
{
    private readonly Mock<IMenstrualPeriodRepository> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly DeleteMenstrualPeriodCommandHandler _handler;
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _periodId = Guid.NewGuid();

    public DeleteMenstrualPeriodCommandHandlerTests()
    {
        _repositoryMock = new Mock<IMenstrualPeriodRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new DeleteMenstrualPeriodCommandHandler(_repositoryMock.Object, _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidPeriod_ShouldDelete()
    {
        // Arrange
        var existingPeriod = new MenstrualPeriod(_userId, new DateOnly(2026, 1, 15), new DateOnly(2026, 1, 20));
        var command = new DeleteMenstrualPeriodCommand(_userId, existingPeriod.Id);

        _repositoryMock.Setup(r => r.GetByIdAsync(existingPeriod.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPeriod);
        _repositoryMock.Setup(r => r.DeleteAsync(It.IsAny<MenstrualPeriod>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<MenstrualPeriod>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenPeriodNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var command = new DeleteMenstrualPeriodCommand(_userId, _periodId);
        _repositoryMock.Setup(r => r.GetByIdAsync(_periodId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((MenstrualPeriod?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(MenstrualPeriodErrors.NotFound);
    }

    [Fact]
    public async Task Handle_WhenPeriodBelongsToAnotherUser_ShouldReturnAccessDenied()
    {
        // Arrange
        var otherUserId = Guid.NewGuid();
        var existingPeriod = new MenstrualPeriod(otherUserId, new DateOnly(2026, 1, 15), new DateOnly(2026, 1, 20));
        var command = new DeleteMenstrualPeriodCommand(_userId, existingPeriod.Id);

        _repositoryMock.Setup(r => r.GetByIdAsync(existingPeriod.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPeriod);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(MenstrualPeriodErrors.AccessDenied);
    }
}

public class GetMenstrualPeriodsQueryHandlerTests
{
    private readonly Mock<IMenstrualPeriodRepository> _repositoryMock;
    private readonly GetMenstrualPeriodsQueryHandler _handler;
    private readonly Guid _userId = Guid.NewGuid();

    public GetMenstrualPeriodsQueryHandlerTests()
    {
        _repositoryMock = new Mock<IMenstrualPeriodRepository>();
        _handler = new GetMenstrualPeriodsQueryHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnPagedPeriods()
    {
        // Arrange
        var periods = new List<MenstrualPeriod>
        {
            new MenstrualPeriod(_userId, new DateOnly(2026, 1, 20), new DateOnly(2026, 1, 25)),
            new MenstrualPeriod(_userId, new DateOnly(2026, 1, 10), new DateOnly(2026, 1, 15)),
            new MenstrualPeriod(_userId, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 5)),
        };

        _repositoryMock.Setup(r => r.GetByUserIdAsync(_userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(periods);

        var query = new GetMenstrualPeriodsQuery(_userId, 1, 2);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Periods.Should().HaveCount(2);
        result.Value.TotalCount.Should().Be(3);
        result.Value.Page.Should().Be(1);
        result.Value.PageSize.Should().Be(2);
        // Should be ordered by StartDate descending
        result.Value.Periods[0].StartDate.Should().Be(new DateOnly(2026, 1, 20));
        result.Value.Periods[1].StartDate.Should().Be(new DateOnly(2026, 1, 10));
    }

    [Fact]
    public async Task Handle_WhenNoPeriods_ShouldReturnEmptyList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByUserIdAsync(_userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<MenstrualPeriod>());

        var query = new GetMenstrualPeriodsQuery(_userId, 1, 20);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Periods.Should().BeEmpty();
        result.Value.TotalCount.Should().Be(0);
    }
}

public class GetMenstrualPeriodByIdQueryHandlerTests
{
    private readonly Mock<IMenstrualPeriodRepository> _repositoryMock;
    private readonly GetMenstrualPeriodByIdQueryHandler _handler;
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _periodId = Guid.NewGuid();

    public GetMenstrualPeriodByIdQueryHandlerTests()
    {
        _repositoryMock = new Mock<IMenstrualPeriodRepository>();
        _handler = new GetMenstrualPeriodByIdQueryHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidPeriod_ShouldReturnPeriod()
    {
        // Arrange
        var existingPeriod = new MenstrualPeriod(_userId, new DateOnly(2026, 1, 15), new DateOnly(2026, 1, 20));
        var query = new GetMenstrualPeriodByIdQuery(_userId, existingPeriod.Id);

        _repositoryMock.Setup(r => r.GetByIdAsync(existingPeriod.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPeriod);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(existingPeriod.Id);
        result.Value.StartDate.Should().Be(new DateOnly(2026, 1, 15));
        result.Value.EndDate.Should().Be(new DateOnly(2026, 1, 20));
    }

    [Fact]
    public async Task Handle_WhenPeriodNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var query = new GetMenstrualPeriodByIdQuery(_userId, _periodId);
        _repositoryMock.Setup(r => r.GetByIdAsync(_periodId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((MenstrualPeriod?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(MenstrualPeriodErrors.NotFound);
    }

    [Fact]
    public async Task Handle_WhenPeriodBelongsToAnotherUser_ShouldReturnAccessDenied()
    {
        // Arrange
        var otherUserId = Guid.NewGuid();
        var existingPeriod = new MenstrualPeriod(otherUserId, new DateOnly(2026, 1, 15), new DateOnly(2026, 1, 20));
        var query = new GetMenstrualPeriodByIdQuery(_userId, existingPeriod.Id);

        _repositoryMock.Setup(r => r.GetByIdAsync(existingPeriod.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPeriod);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(MenstrualPeriodErrors.AccessDenied);
    }
}
