using FluentAssertions;
using Tomouh.Shared.Contracts.Auth;

namespace Tomouh.Auth.Domain.UnitTests;

public class UserTfaStatusTests
{
    [Fact]
    public void ChangeTFAStatus_WhenPasswordIsValidAndStatusChanges_ShouldUpdateStatusAndRaiseTfaStatusChangedEvent()
    {
        // Arrange
        var hasher = UserTestHelpers.CreatePasswordHasherMock();
        var user = UserTestHelpers.CreateDummyUser(hasher.Object);
        var initialEventsCount = user.IntegrationEvents.Count;

        // Act
        var result = user.ChangeTFAStatus(
            isEnabled: true,
            password: UserTestHelpers.DefaultPassword,
            passwordHasher: hasher.Object);

        // Assert
        result.IsDone.Should().BeTrue();
        user.TFA.IsTFAEnabled.Should().BeTrue();
        user.TFA.TFAEnabledAt.Should().NotBeNull();

        user.IntegrationEvents.Count.Should().Be(initialEventsCount + 2);
        user.IntegrationEvents.Should().Contain(e => e is UserTfaStatusChangedEvent);
    }

    [Fact]
    public void ChangeTFAStatus_WhenStatusIsSame_ShouldReturnErrorAndNotRaiseEvent()
    {
        // Arrange
        var hasher = UserTestHelpers.CreatePasswordHasherMock();
        var user = UserTestHelpers.CreateDummyUser(hasher.Object);
        user.ChangeTFAStatus(
            isEnabled: true,
            password: UserTestHelpers.DefaultPassword,
            passwordHasher: hasher.Object);
        var eventsCountAfterFirstChange = user.IntegrationEvents.Count;

        // Act
        var result = user.ChangeTFAStatus(
            isEnabled: true,
            password: UserTestHelpers.DefaultPassword,
            passwordHasher: hasher.Object);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(UserErrors.TFAStatusUnchanged);
        user.IntegrationEvents.Count.Should().Be(eventsCountAfterFirstChange);
    }

    [Fact]
    public void ChangeTFAStatus_WhenPasswordIsInvalid_ShouldReturnError()
    {
        // Arrange
        var hasher = UserTestHelpers.CreatePasswordHasherMock();
        var user = UserTestHelpers.CreateDummyUser(hasher.Object);

        // Act
        var result = user.ChangeTFAStatus(
            isEnabled: true,
            password: "WrongPassword123",
            passwordHasher: hasher.Object);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(UserErrors.InvalidPassword);
        user.TFA.IsTFAEnabled.Should().BeFalse();
        user.IntegrationEvents.Should().NotContain(e => e is UserTfaStatusChangedEvent);
    }
}
