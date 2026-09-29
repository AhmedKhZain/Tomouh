using FluentAssertions;
using Tomouh.Shared.Contracts.Auth;
using Tomouh.Shared.Contracts.Common;
using Tomouh.Shared.Kernel.Enums;

namespace Tomouh.Auth.Domain.UnitTests;

public class UserPermissionManagementTests
{
    private readonly Guid _executorId = Guid.NewGuid();

    [Fact]
    public void GrantPermission_WhenPermissionIsNew_ShouldAddPermissionAndRaiseAuditEvent()
    {
        // Arrange
        var user = UserTestHelpers.CreateDummyUser();

        // Act
        var result = user.GrantPermission(Permissions.User.Add, _executorId);

        // Assert
        result.IsDone.Should().BeTrue();
        user.Permissions.Should().Contain(Permissions.User.Add);
        user.IntegrationEvents.Should().Contain(e => e is AuditLogedEvent);
        user.IntegrationEvents.Should().Contain(e => e is UserPermissionsChangedEvent);
    }

    [Fact]
    public void GrantPermission_WhenPermissionAlreadyExists_ShouldReturnError()
    {
        // Arrange
        var user = UserTestHelpers.CreateDummyUser();
        user.GrantPermission(Permissions.User.Add, _executorId);
        var eventsCountAfterFirstGrant = user.IntegrationEvents.Count;

        // Act
        var result = user.GrantPermission(Permissions.User.Add, _executorId);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(UserErrors.PermissionAlreadyExists);
        user.IntegrationEvents.Count.Should().Be(eventsCountAfterFirstGrant);
    }

    [Fact]
    public void RevokePermission_WhenPermissionExists_ShouldRemovePermissionAndRaiseAuditEvent()
    {
        // Arrange
        var user = UserTestHelpers.CreateDummyUser();
        user.GrantPermission(Permissions.User.Add, _executorId);

        // Act
        var result = user.RevokePermission(Permissions.User.Add, _executorId);

        // Assert
        result.IsDone.Should().BeTrue();
        user.Permissions.Should().NotContain(Permissions.User.Add);
        user.IntegrationEvents.Should().Contain(e => e is AuditLogedEvent);
        user.IntegrationEvents.Should().Contain(e => e is UserPermissionsChangedEvent);
    }

    [Fact]
    public void RevokePermission_WhenPermissionDoesNotExist_ShouldReturnError()
    {
        // Arrange
        var user = UserTestHelpers.CreateDummyUser();

        // Act
        var result = user.RevokePermission(Permissions.User.Delete, _executorId);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(UserErrors.PermissionDoesNotExist);
        user.Permissions.Should().NotContain(Permissions.User.Delete);
    }

    [Fact]
    public void HasPermission_ShouldReturnTrueIfGrantedAndFalseIfNot()
    {
        // Arrange
        var user = UserTestHelpers.CreateDummyUser();

        // Act
        user.GrantPermission(Permissions.User.Add, _executorId);

        // Assert
        user.HasPermission(Permissions.User.Add).Should().BeTrue();
        user.HasPermission(Permissions.User.Delete).Should().BeFalse();
    }
}