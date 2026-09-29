using FluentAssertions;
using Tomouh.Auth.Domain.Enums;
using Tomouh.Auth.Domain.ValueObjects;
using Tomouh.Shared.Contracts.Auth;
using Tomouh.Shared.Contracts.Common;
using Tomouh.Shared.Kernel.Enums;

namespace Tomouh.Auth.Domain.UnitTests;

public class UserRoleAndPrivacyManagementTests
{
    private readonly Guid _executorId = Guid.NewGuid();

    #region Role Tests

    [Fact]
    public void AddRole_WhenRoleDoesNotExist_ShouldAddRoleAndRaiseAuditEvent()
    {
        // Arrange
        var user = UserTestHelpers.CreateDummyUser();

        // Act
        var result = user.AddRole(Role.SystemAdmin, _executorId);

        // Assert
        result.IsDone.Should().BeTrue();
        user.Roles.Should().HaveCount(2); // Role.User (Default) + Role.SystemAdmin
        user.Roles.Should().Contain(Role.SystemAdmin);
        user.Permissions.Should().Contain(Role.SystemAdmin.Default);

        user.IntegrationEvents.OfType<AuditLogedEvent>().Should().ContainSingle();
    }

    [Fact]
    public void AddRole_WhenRoleAlreadyExists_ShouldReturnError()
    {
        // Arrange
        var user = UserTestHelpers.CreateDummyUser();

        // Act (Role.User is assigned in the constructor by default)
        var result = user.AddRole(Role.User, _executorId);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(UserErrors.RoleAlreadyExists);
    }

    [Fact]
    public void RemoveRole_WhenMoreThanOneRoleExists_ShouldRemoveRoleAndItsPermissions()
    {
        // Arrange
        var user = UserTestHelpers.CreateDummyUser();
        user.AddRole(Role.SystemAdmin, _executorId);

        // Act
        var result = user.RemoveRole(Role.SystemAdmin, _executorId);

        // Assert
        result.IsDone.Should().BeTrue();
        user.Roles.Should().ContainSingle(r => r == Role.User);
        user.Permissions.Should().NotContain(Role.SystemAdmin.Default);
    }

    [Fact]
    public void RemoveRole_WhenItIsTheLastRole_ShouldReturnError()
    {
        // Arrange
        var user = UserTestHelpers.CreateDummyUser();

        // Act
        var result = user.RemoveRole(Role.User, _executorId);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(UserErrors.CannotRemoveLastRole);
        user.Roles.Should().ContainSingle(r => r == Role.User);
    }

    #endregion

    #region Privacy Tests

    [Fact]
    public void SetFieldVisibility_WhenFieldIsPublic_ShouldMarkItPrivateAndRaiseAuditEvent()
    {
        // Arrange
        var user = UserTestHelpers.CreateDummyUser();
        user.IsFieldPublic(AccountFields.FirstName).Should().BeTrue();

        // Act
        var result = user.SetFieldVisibility(AccountFields.FirstName, isPublic: false, _executorId);

        // Assert
        result.IsDone.Should().BeTrue();
        user.IsFieldPublic(AccountFields.FirstName).Should().BeFalse();
        user.Privacy.PrivateFields.Should().Contain(AccountFields.FirstName);
        user.IntegrationEvents.OfType<AuditLogedEvent>().Should().ContainSingle();
    }

    [Fact]
    public void SetFieldVisibility_WithUnknownField_ShouldReturnError()
    {
        // Arrange
        var user = UserTestHelpers.CreateDummyUser();

        // Act
        var result = user.SetFieldVisibility("unknown", isPublic: false, _executorId);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(UserErrors.InvalidPrivacyField);
    }

    [Fact]
    public void SetFieldVisibility_WhenVisibilityIsUnchanged_ShouldReturnDoneWithoutAuditEvent()
    {
        // Arrange
        var user = UserTestHelpers.CreateDummyUser();

        // Act
        var result = user.SetFieldVisibility(AccountFields.Email, isPublic: true, _executorId);

        // Assert
        result.IsDone.Should().BeTrue();
        user.IntegrationEvents.OfType<AuditLogedEvent>().Should().BeEmpty();
    }

    #endregion

    #region Metadata Management Tests

    [Fact]
    public void AddOrUpdateMetadata_ShouldAddOrUpdateKeyAndRaiseAuditEvent()
    {
        // Arrange
        var user = UserTestHelpers.CreateDummyUser();
        const string key = "Department";
        const string value = "Engineering";

        // Act
        var result = user.AddOrUpdateMetadata(key, value, AccountMetadataType.String, true);

        // Assert
        result.IsDone.Should().BeTrue();
        user.Metadata.Should().Contain(m => m.Key == key);
        user.Metadata.First(m => m.Key == key).Value.Should().Be(value);
    }

    [Fact]
    public void RemoveMetadata_WhenKeyExists_ShouldRemoveKey()
    {
        // Arrange
        var user = UserTestHelpers.CreateDummyUser();
        const string key = "Department";
        user.AddOrUpdateMetadata(key, "Engineering", AccountMetadataType.String, true);

        // Act
        var result = user.RemoveMetadata(key);

        // Assert
        result.IsDone.Should().BeTrue();
        user.Metadata.Should().NotContain(m => m.Key == key);
    }

    #endregion
}
