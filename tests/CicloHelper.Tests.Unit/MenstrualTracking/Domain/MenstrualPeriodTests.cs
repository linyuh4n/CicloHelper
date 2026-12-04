using CicloHelper.Domain.MenstrualTracking;
using FluentAssertions;
using Xunit;

namespace CicloHelper.Tests.Unit.MenstrualTracking.Domain;

public class MenstrualPeriodTests
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly DateOnly _startDate = new DateOnly(2026, 1, 15);
    private readonly DateOnly _endDate = new DateOnly(2026, 1, 20);

    [Fact]
    public void Create_WithValidData_ShouldCreatePeriod()
    {
        // Act
        var period = new MenstrualPeriod(_userId, _startDate, _endDate);

        // Assert
        period.UserId.Should().Be(_userId);
        period.StartDate.Should().Be(_startDate);
        period.EndDate.Should().Be(_endDate);
        period.IsOngoing.Should().BeFalse();
        period.DurationDays.Should().Be(6); // 15 to 20 inclusive = 6 days
    }

    [Fact]
    public void Create_WithoutEndDate_ShouldCreateOngoingPeriod()
    {
        // Act
        var period = new MenstrualPeriod(_userId, _startDate);

        // Assert
        period.UserId.Should().Be(_userId);
        period.StartDate.Should().Be(_startDate);
        period.EndDate.Should().BeNull();
        period.IsOngoing.Should().BeTrue();
        period.DurationDays.Should().BeNull();
    }

    [Fact]
    public void UpdateStartDate_WithValidDate_ShouldUpdate()
    {
        // Arrange
        var period = new MenstrualPeriod(_userId, _startDate, _endDate);
        var newStartDate = new DateOnly(2026, 1, 10);

        // Act
        period.UpdateStartDate(newStartDate);

        // Assert
        period.StartDate.Should().Be(newStartDate);
        period.EndDate.Should().Be(_endDate);
        period.DurationDays.Should().Be(11); // 10 to 20 inclusive = 11 days
    }

    [Fact]
    public void UpdateStartDate_AfterEndDate_ShouldThrow()
    {
        // Arrange
        var period = new MenstrualPeriod(_userId, _startDate, _endDate);
        var invalidStartDate = new DateOnly(2026, 1, 25);

        // Act & Assert
        var action = () => period.UpdateStartDate(invalidStartDate);
        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Start date cannot be after end date.");
    }

    [Fact]
    public void UpdateEndDate_WithValidDate_ShouldUpdate()
    {
        // Arrange
        var period = new MenstrualPeriod(_userId, _startDate, _endDate);
        var newEndDate = new DateOnly(2026, 1, 25);

        // Act
        period.UpdateEndDate(newEndDate);

        // Assert
        period.EndDate.Should().Be(newEndDate);
        period.DurationDays.Should().Be(11); // 15 to 25 inclusive = 11 days
    }

    [Fact]
    public void UpdateEndDate_BeforeStartDate_ShouldThrow()
    {
        // Arrange
        var period = new MenstrualPeriod(_userId, _startDate, _endDate);
        var invalidEndDate = new DateOnly(2026, 1, 10);

        // Act & Assert
        var action = () => period.UpdateEndDate(invalidEndDate);
        action.Should().Throw<InvalidOperationException>()
            .WithMessage("End date cannot be before start date.");
    }

    [Fact]
    public void Finalize_WithValidDate_ShouldFinalizeOngoingPeriod()
    {
        // Arrange
        var period = new MenstrualPeriod(_userId, _startDate);

        // Act
        period.Finalize(_endDate);

        // Assert
        period.EndDate.Should().Be(_endDate);
        period.IsOngoing.Should().BeFalse();
        period.DurationDays.Should().Be(6);
    }

    [Fact]
    public void Finalize_BeforeStartDate_ShouldThrow()
    {
        // Arrange
        var period = new MenstrualPeriod(_userId, _startDate);
        var invalidEndDate = new DateOnly(2026, 1, 10);

        // Act & Assert
        var action = () => period.Finalize(invalidEndDate);
        action.Should().Throw<InvalidOperationException>()
            .WithMessage("End date cannot be before start date.");
    }

    [Fact]
    public void Reopen_WhenFinalized_ShouldRemoveEndDate()
    {
        // Arrange
        var period = new MenstrualPeriod(_userId, _startDate, _endDate);

        // Act
        period.Reopen();

        // Assert
        period.EndDate.Should().BeNull();
        period.IsOngoing.Should().BeTrue();
        period.DurationDays.Should().BeNull();
    }

    [Fact]
    public void DurationDays_ShouldCalculateInclusiveDays()
    {
        // Arrange & Act
        var period = new MenstrualPeriod(_userId, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 1));

        // Assert - Same day = 1 day
        period.DurationDays.Should().Be(1);
    }

    [Fact]
    public void DurationDays_ForMultiDayPeriod_ShouldCalculateCorrectly()
    {
        // Arrange & Act
        var period = new MenstrualPeriod(_userId, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 5));

        // Assert - 1, 2, 3, 4, 5 = 5 days
        period.DurationDays.Should().Be(5);
    }
}
