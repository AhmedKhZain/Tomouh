using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;
using Tomouh.Auth.Domain.Enums;
using Tomouh.Auth.Domain.Events;
using Tomouh.Auth.Domain.Interfaces;
using Tomouh.Auth.Domain.ValueObjects;
using Tomouh.Shared.Contracts.Auth;
using Tomouh.Shared.Contracts.Common;
using Tomouh.Shared.Kernel.AuditLogs;
using Tomouh.Shared.Kernel.BaseTypes;
using Tomouh.Shared.Kernel.ResultOf;

namespace Tomouh.Auth.Domain.Entities;

[BsonIgnoreExtraElements]
public class User : AuditableAggregateRoot
{
    public static readonly string NameOfUser = typeof(User).Name;

    public Name Name { get; private set; } = null!;
    public TFAStatus TFA { get; private set; } = null!;
    public EmailStatus MainEmail { get; private set; } = null!;
    public AccountStatus Status { get; private set; } = null!;

    private HashSet<string> _permissions = new(StringComparer.OrdinalIgnoreCase);
    [JsonPropertyName("permissions")]
    public IReadOnlyCollection<string> Permissions => _permissions;

    // Computed property combining FirstName and LastName dynamically
    [JsonIgnore]
    public string FullName => $"{Name.FirstName} {Name.LastName}";
    [JsonIgnore]
    public string ShowName => Name.ShowName;


    private List<ExternalLogin> _externalLogins = new();
    [JsonPropertyName("externalLogins")]
    public IReadOnlyCollection<ExternalLogin> ExternalLogins => _externalLogins.AsReadOnly();


    private string? _passwordHash;
    [JsonInclude]
    [JsonPropertyName("passwordHash")]
    private string? PasswordHash => _passwordHash;
    public string? ProfilePhotoPath { get; private set; }

    private HashSet<Role> _roles = new();
    [JsonPropertyName("roles")]
    public IReadOnlyCollection<Role> Roles => _roles;

    /// <summary>
    /// Field-level visibility settings owned by the account holder.
    /// Every field, including the name parts, can be private.
    /// </summary>
    public AccountPrivacy Privacy { get; private set; } = AccountPrivacy.Public;

    private HashSet<AccountMetadata> _metadata = new();
    [JsonPropertyName("metadata")]
    public IReadOnlyCollection<AccountMetadata> Metadata => _metadata;

    // Private Constructor ??? Standard Registration
    // Private Constructor ??? Standard Registration
    private User(
        string showName,
        string firstName,
        string lastName,
        string email,
        string? profilePhotoPath = null,
        ExternalLogin? initialExternalLogin = null)
        : base(Guid.NewGuid(), null)
    {
        Name = new Name(showName, firstName, lastName);

        bool isConfirmed = initialExternalLogin is not null;
        MainEmail = new EmailStatus(email, isEmailConfirmed: isConfirmed, confirmedAt: isConfirmed ? DateTime.UtcNow : null);

        TFA = new TFAStatus();
        Status = new AccountStatus();
        ProfilePhotoPath = profilePhotoPath;
        _roles = new HashSet<Role>();
        Privacy = AccountPrivacy.Public;
        _externalLogins = new List<ExternalLogin>();

        if (initialExternalLogin is not null)
        {
            _externalLogins.Add(initialExternalLogin);
        }

        // Every account starts with the base role and its default permissions.
        _roles.Add(Role.User);
        _permissions.UnionWith(Role.User.Default);
    }

    public static ResultOf<User> CreateLocal(
        string showName,
        string firstName,
        string lastName,
        string email,
        string password,
        IPasswordHasher passwordHasher)
    {
        var user = new User(showName, firstName, lastName, email);
        var passwordResult = user.SetNewPassword(password, passwordHasher);

        if (passwordResult.IsFailure)
        {
            return passwordResult.Error!;
        }

        user.AddIntegrationEvent(new UserCreatedEvent(
            UserId: user.Id,
            ShowName: user.Name.ShowName,
            FullName: user.FullName,
            Email: user.MainEmail.Email
        ));
        return user;
    }

    /// <summary>
    /// Creates a user account initialized from an external OAuth provider payload.
    /// </summary>
    public static User CreateFromExternalProvider(
        string provider,
        string subjectId,
        string email,
        string firstName,
        string lastName,
        string? profilePhotoPath = null,
        string? showName = null)
    {
        var trimmedFirstName = firstName?.Trim() ?? string.Empty;
        var trimmedLastName = lastName?.Trim() ?? string.Empty;
        var effectiveShowName = string.IsNullOrWhiteSpace(showName)
            ? $"{trimmedFirstName} {trimmedLastName}"
            : showName;

        var externalLogin = ExternalLogin.Create(provider, subjectId);

        var user = new User(
            showName: effectiveShowName,
            firstName: trimmedFirstName,
            lastName: trimmedLastName,
            email: email,
            profilePhotoPath: profilePhotoPath,
            initialExternalLogin: externalLogin
        );

        user.AddIntegrationEvent(new UserCreatedEvent(
            UserId: user.Id,
            ShowName: user.Name.ShowName,
            FullName: user.FullName,
            Email: user.MainEmail.Email
        ));

        return user;
    }
    [JsonIgnore]
    public bool CanRemoveLastLogin => !string.IsNullOrWhiteSpace(_passwordHash) || _externalLogins.Count > 1;

    #region External Logins Management

    /// <summary>
    /// Links a new external OAuth provider login to this user account.
    /// </summary>
    public ResultOf<Done> AddExternalLogin(string provider, string subjectId)
    {
        if (_externalLogins.Any(l => l.Provider.Equals(provider, StringComparison.OrdinalIgnoreCase)))
        {
            return UserErrors.ExternalLoginAlreadyExists;
        }

        _externalLogins.Add(ExternalLogin.Create(provider, subjectId));

        AddIntegrationEvent(new ExternalLoginAddedEvent(
            UserId: Id,
            Provider: provider,
            SubjectId: subjectId,
            Timestamp: DateTime.UtcNow));

        MarkUpdated();

        return Done.Default;
    }

    /// <summary>
    /// Removes an existing external OAuth provider login from this user account.
    /// </summary>
    public ResultOf<Done> RemoveExternalLogin(string provider)
    {
        var existing = _externalLogins.FirstOrDefault(l => l.Provider.Equals(provider, StringComparison.OrdinalIgnoreCase));
        if (existing is null)
        {
            return UserErrors.ExternalLoginNotFound;
        }
        if (!CanRemoveLastLogin)
        {
            return UserErrors.CannotRemoveLastLoginMethod;
        }

        _externalLogins.Remove(existing);

        AddIntegrationEvent(new ExternalLoginRemovedEvent(
            UserId: Id,
            Provider: existing.Provider,
            SubjectId: existing.SubjectId,
            Timestamp: DateTime.UtcNow));

        MarkUpdated();

        return Done.Default;
    }

    #endregion

    #region Json & MongoDB Deserialization Constructor

    [BsonConstructor]
    [JsonConstructor]
    private User(
        Guid id,
        Name name,
        EmailStatus mainEmail,
        TFAStatus tfa,
        AccountStatus status,
        string? passwordHash,
        IReadOnlyCollection<Role>? roles,
        IReadOnlyCollection<ExternalLogin>? externalLogins,
        string? profilePhotoPath,
        AccountPrivacy? privacy,
        IReadOnlyCollection<AccountMetadata>? metadata,
        IReadOnlyCollection<string>? permissions,
        DateTime? lastUpdate,
        DateTime createdAt,
        Guid? createdBy) : base(id, null)
    {
        Id = id;
        Name = name;
        MainEmail = mainEmail;
        TFA = tfa;
        Status = status;
        _passwordHash = passwordHash;
        ProfilePhotoPath = profilePhotoPath;
        _roles = roles is null ? new HashSet<Role>() : new HashSet<Role>(roles);
        Privacy = privacy ?? AccountPrivacy.Public;
        _externalLogins = externalLogins?.ToList() ?? new List<ExternalLogin>();
        _metadata = metadata is null ? new HashSet<AccountMetadata>() : new HashSet<AccountMetadata>(metadata);
        _permissions = permissions is null
            ? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            : new HashSet<string>(permissions, StringComparer.OrdinalIgnoreCase);
        CreatedAt = createdAt;
        LastUpdate = lastUpdate;
        CreatedBy = createdBy;
    }

    #endregion

    #region Roles Management

    /// <summary>
    /// Adds a role directly to the user account and aggregates the role's default permissions.
    /// Roles live on the user itself; there are no separate profile entities.
    /// </summary>
    /// <param name="role">The role to add.</param>
    /// <param name="executedByUserId">The unique identifier of the user performing this action.</param>
    /// <returns>A result indicating success (Done) or an error when the role is invalid or already held.</returns>
    public ResultOf<Done> AddRole(Role role, Guid executedByUserId)
    {
        if (role is null)
        {
            return UserErrors.InvalidRole;
        }

        if (_roles.Contains(role))
        {
            return UserErrors.RoleAlreadyExists;
        }

        var audit = AuditLog.Create(
            originalState: this,
            action: AuditActionType.Update,
            editedEntityName: NameOfUser,
            customEntityId: Id.ToString()
        );

        _roles.Add(role);
        _permissions.UnionWith(role.Default);

        audit.SetCreator(executedByUserId);
        AddIntegrationEvent(new AuditLogedEvent(audit));
        MarkUpdated();

        return Done.Created;
    }

    /// <summary>
    /// Removes a role from the user account and drops the role's default permissions.
    /// The last remaining role cannot be removed.
    /// </summary>
    /// <param name="role">The role to remove.</param>
    /// <param name="executedByUserId">The unique identifier of the user performing this action.</param>
    /// <returns>A result indicating success (Done) or an error when the role is not held or is the last one.</returns>
    public ResultOf<Done> RemoveRole(Role role, Guid executedByUserId)
    {
        if (role is null)
        {
            return UserErrors.InvalidRole;
        }

        if (!_roles.Contains(role))
        {
            return UserErrors.RoleNotFound;
        }

        if (_roles.Count == 1)
        {
            return UserErrors.CannotRemoveLastRole;
        }

        var audit = AuditLog.Create(
            originalState: this,
            action: AuditActionType.Update,
            editedEntityName: NameOfUser,
            customEntityId: Id.ToString()
        );

        _roles.Remove(role);
        _permissions.ExceptWith(role.Default);

        audit.SetCreator(executedByUserId);
        AddIntegrationEvent(new AuditLogedEvent(audit));
        MarkUpdated();

        return Done.Updated;
    }

    /// <summary>
    /// Determines whether the user holds the specified role.
    /// </summary>
    public bool HasRole(Role role) => _roles.Contains(role);

    #endregion

    #region Permissions Management

    /// <summary>
    /// Grants a specific permission to the user and triggers the associated audit and integration events.
    /// </summary>
    /// <param name="permission">The permission string to be granted.</param>
    /// <param name="executedByUserId">The unique identifier of the user performing this action.</param>
    /// <returns>A result indicating success (Done) or an error if the permission already exists.</returns>
    public ResultOf<Done> GrantPermission(string permission, Guid executedByUserId)
    {
        if (!_permissions.Add(permission))
        {
            return UserErrors.PermissionAlreadyExists;
        }

        var audit = AuditLog.Create(
            originalState: this,
            action: AuditActionType.Update,
            editedEntityName: NameOfUser,
            customEntityId: Id.ToString()
        );

        audit.SetCreator(executedByUserId);
        AddIntegrationEvent(new AuditLogedEvent(audit));
        AddIntegrationEvent(new UserPermissionsChangedEvent(
            UserId: Id,
            Permission: permission,
            IsGranted: true,
            Timestamp: DateTime.UtcNow,
            ChangedBy: executedByUserId));

        MarkUpdated();

        return Done.Default;
    }

    /// <summary>
    /// Revokes a specific permission from the user and triggers the associated audit and integration events.
    /// </summary>
    /// <param name="permission">The permission string to be revoked.</param>
    /// <param name="executedByUserId">The unique identifier of the user performing this action.</param>
    /// <returns>A result indicating success (Done) or an error if the permission does not exist.</returns>
    public ResultOf<Done> RevokePermission(string permission, Guid executedByUserId)
    {
        if (!_permissions.Remove(permission))
        {
            return UserErrors.PermissionDoesNotExist;
        }

        var audit = AuditLog.Create(
            originalState: this,
            action: AuditActionType.Update,
            editedEntityName: NameOfUser,
            customEntityId: Id.ToString()
        );

        audit.SetCreator(executedByUserId);
        AddIntegrationEvent(new AuditLogedEvent(audit));
        AddIntegrationEvent(new UserPermissionsChangedEvent(
            UserId: Id,
            Permission: permission,
            IsGranted: false,
            Timestamp: DateTime.UtcNow,
            ChangedBy: executedByUserId));

        MarkUpdated();

        return Done.Default;
    }

    /// <summary>
    /// Determines whether the user currently holds the specified permission.
    /// </summary>
    /// <param name="permission">The permission string to check.</param>
    /// <returns>True when the permission is granted; otherwise false.</returns>
    public bool HasPermission(string permission) => _permissions.Contains(permission);

    #endregion

    #region Privacy Management

    /// <summary>
    /// Sets whether a single account field is visible to other users.
    /// Every field, including the individual name parts, can be private.
    /// </summary>
    /// <param name="field">One of the names defined by <see cref="AccountFields"/>.</param>
    /// <param name="isPublic">True to expose the field, false to hide it from other users.</param>
    /// <param name="executedByUserId">The unique identifier of the user performing this action.</param>
    public ResultOf<Done> SetFieldVisibility(string field, bool isPublic, Guid executedByUserId)
    {
        if (!AccountFields.IsValid(field))
        {
            return UserErrors.InvalidPrivacyField;
        }

        var normalized = AccountFields.Normalize(field);

        if (Privacy.IsPublic(normalized) == isPublic)
        {
            return Done.Default;
        }

        var audit = AuditLog.Create(
            originalState: this,
            action: AuditActionType.Update,
            editedEntityName: NameOfUser,
            customEntityId: Id.ToString()
        );

        Privacy = Privacy.WithVisibility(normalized, isPublic);

        audit.SetCreator(executedByUserId);
        AddIntegrationEvent(new AuditLogedEvent(audit));
        MarkUpdated();

        return Done.Updated;
    }

    /// <summary>
    /// Tells whether a field is publicly visible regardless of who is looking.
    /// </summary>
    public bool IsFieldPublic(string field) => Privacy.IsPublic(field);

    #endregion

    #region General Metadata Management

    /// <summary>
    /// Adds or updates a general metadata key-value pair on the user and triggers an update audit log event.
    /// </summary>
    /// <param name="key">The metadata key configuration entry.</param>
    /// <param name="value">The metadata value payload linked to the entry key.</param>
    /// <param name="executedByUserId">The unique identifier of the user performing this action.</param>
    /// <returns>A result indicating success (Done) or an error if audit logging fails.</returns>
    public ResultOf<Done> AddOrUpdateMetadata(string key, string value, AccountMetadataType type, bool isPublic)
    {
        var audit = AuditLog.Create(
            originalState: this,
            action: AuditActionType.Update,
            editedEntityName: NameOfUser,
            customEntityId: Id.ToString()
        );

        var existing = _metadata.FirstOrDefault(m => m.Key == key);

        if (existing is not null)
        {
            var updated = existing.WithValue(value, isPublic, type);
            _metadata.Remove(existing);
            _metadata.Add(updated);
        }
        else
        {
            _metadata.Add(new AccountMetadata(key, value, isPublic: isPublic, createdAt: DateTime.UtcNow, metadataType: type));
        }

        audit.SetCreator(Id);
        AddIntegrationEvent(new AuditLogedEvent(audit));
        MarkUpdated();

        return Done.Updated;
    }

    /// <summary>
    /// Removes a general metadata key from the user and triggers an update audit log event.
    /// </summary>
    /// <param name="key">The metadata key entry configuration to be removed.</param>
    /// <param name="executedByUserId">The unique identifier of the user performing this action.</param>
    /// <returns>A result indicating success (Done) or an error if the key metadata entry is not found.</returns>
    public ResultOf<Done> RemoveMetadata(string key)
    {
        var existing = _metadata.FirstOrDefault(m => m.Key == key);

        if (existing is null)
        {
            return UserErrors.MetadataNotFound;
        }

        var audit = AuditLog.Create(
            originalState: this,
            action: AuditActionType.Update,
            editedEntityName: NameOfUser,
            customEntityId: Id.ToString()
        );

        _metadata.Remove(existing);

        audit.SetCreator(Id);
        AddIntegrationEvent(new AuditLogedEvent(audit));
        MarkUpdated();

        return Done.Updated;
    }

    #endregion

    #region Authentication & Password

    /// <summary>
    /// Validates whether the incoming text password matches the stored password hash.
    /// </summary>
    public ResultOf<bool> IsCorrectPasswordHash(string password, IPasswordHasher passwordHasher)
    {
        return passwordHasher.IsCorrectPassword(password, _passwordHash);
    }

    /// <summary>
    /// Securely changes the user's password hash using the provided domain hashing service.
    /// </summary>
    public ResultOf<Done> SetNewPassword(string password, IPasswordHasher passwordHasher)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            return UserErrors.EmptyPassword;
        }

        var passwordHashResult = passwordHasher.HashPassword(password);
        if (passwordHashResult.IsFailure)
        {
            return passwordHashResult.Error!;
        }

        _passwordHash = passwordHashResult.Value;
        return Done.Default;
    }

    /// <summary>
    /// Confirms the user's email address verification state.
    /// </summary>
    public ResultOf<Done> ConfirmEmail(
        UserToken token,
        string tokenValue,
        ITokenHasher hasher)
    {
        if (token is null || token.TokenType != TokenType.EmailConfirmation)
        {
            return UserErrors.InvalidTokenType;
        }
        if (MainEmail.IsEmailConfirmed)
        {
            return UserErrors.EmailAlreadyConfirmed;
        }
        var audit = AuditLog.Create(
            originalState: this,
            action: AuditActionType.Update,
            editedEntityName: NameOfUser,
            customEntityId: Id.ToString()
        );
        audit.SetCreator(Id);

        var markUsedResult = token.MarkUsed(tokenValue, hasher);
        if (markUsedResult.IsFailure)
        {
            return markUsedResult.Error!;
        }

        MainEmail = new EmailStatus(MainEmail.Email, true, DateTime.UtcNow);
        AddIntegrationEvent(new AuditLogedEvent(audit));
        MarkUpdated();
        return Done.Default;
    }


    /// <summary>
    /// Generates a new Domain UserToken instance using the provided token type specification and string hasher.
    /// Publishes a token creation event containing necessary notification dispatch details.
    /// </summary>
    public ResultOf<UserToken> GenerateToken(
        TokenType tokenType,
        ITokenHasher hasher,
        out string plainToken)
    {
        var tokenCreateResult = UserToken.Create(Id, tokenType, hasher, out plainToken);
        if (tokenCreateResult.IsFailure)
        {
            return tokenCreateResult.Error!;
        }

        var tokenEntity = tokenCreateResult.Value;
        var expiresAt = tokenEntity.CreatedAt.Add(tokenType.Expiration);

        // Refresh tokens are delivered via an HttpOnly cookie and have no notification-channel
        // counterpart in CommmonTokenType, so they must not be parsed into a token event.
        if (Enum.TryParse<CommmonTokenType>(tokenEntity.TokenType.Name, out var commonTokenType))
        {
            AddIntegrationEvent(new UserTokenCreatedEvent(
                UserId: Id,
                UserEmail: MainEmail.Email,
                ShowName: Name.ShowName,
                PlainToken: plainToken,
                TokenType: commonTokenType,
                ExpiresAt: expiresAt
            ));
        }

        return tokenEntity;
    }

    /// <summary>
    /// Updates the core profile values for the user account entity. Resets email confirmation state if updated.
    /// </summary>
    public void UpdateUserData(
        string? showName = null,
        string? firstName = null,
        string? lastName = null,
        string? email = null)
    {
        var audit = AuditLog.Create(
            originalState: this,
            action: AuditActionType.Update,
            editedEntityName: NameOfUser,
            customEntityId: Id.ToString()
        );
        audit.SetCreator(Id);

        Name = new Name(
                showName?.Trim() ?? Name.ShowName,
                firstName?.Trim() ?? Name.FirstName,
                lastName?.Trim() ?? Name.LastName
            );

        if (email is not null && !email.Equals(MainEmail.Email.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            MainEmail = new EmailStatus(email, isEmailConfirmed: false, confirmedAt: null);
        }

        MarkUpdated();
        AddIntegrationEvent(new AuditLogedEvent(audit));
        AddIntegrationEvent(new UserDataUpdated(
            UserId: Id,
            ShowName: Name.ShowName,
            FirstName: Name.FirstName,
            LastName: Name.LastName,
            Email: MainEmail.Email
        ));

    }
    /// <summary>
    /// Modifies the Two-Factor Authentication state flag for the identity record.
    /// </summary>
    public ResultOf<Done> ChangeTFAStatus(bool isEnabled, string password, IPasswordHasher passwordHasher)
    {
        var passwordCheck = IsCorrectPasswordHash(password, passwordHasher);
        if (passwordCheck.IsFailure || !passwordCheck.Value)
        {
            return UserErrors.InvalidPassword;
        }

        if (TFA.IsTFAEnabled == isEnabled)
        {
            return UserErrors.TFAStatusUnchanged;
        }

        var audit = AuditLog.Create(
            originalState: this,
            action: AuditActionType.Update,
            editedEntityName: NameOfUser,
            customEntityId: Id.ToString(),
            createdBy: Id
        );

        TFA = new TFAStatus(isEnabled, isEnabled ? DateTime.UtcNow : null);

        AddIntegrationEvent(new UserTfaStatusChangedEvent(
            UserId: Id,
            IsTfaEnabled: isEnabled,
            Timestamp: DateTime.UtcNow,
            TfaEnabledAt: isEnabled ? DateTime.UtcNow : null));

        MarkUpdated();
        AddIntegrationEvent(new AuditLogedEvent(audit));

        return Done.Updated;
    }
    /// <summary>
    /// Spawns an integration event payload representing a request to generate a new TFA token sequence.
    /// </summary>

    #endregion


    #region Account Status Management

    /// <summary>
    /// Deactivates or activates the user account state and triggers an update audit log event.
    /// </summary>
    /// <param name="isActive">The desired activation status state indicator.</param>
    /// <param name="executedByUserId">The unique identifier of the user performing this action.</param>
    /// <returns>A result indicating success (Done).</returns>
    public ResultOf<Done> SetAccountActivationStatus(bool isActive, Guid executedByUserId)
    {
        if (Status.IsActive == isActive)
        {
            return Done.Default;
        }

        var audit = AuditLog.Create(
            originalState: this,
            action: AuditActionType.Update,
            editedEntityName: NameOfUser,
            customEntityId: Id.ToString()
        );

        Status = new AccountStatus(
            isActive,
            Status.IsCommentingDisabled,
            Status.CommentingDisabledAt,
            Status.IsBlocked,
            Status.BlockedAt);

        if (isActive)
        {
            AddIntegrationEvent(new UserActivatedEvent(Id, DateTime.UtcNow, executedByUserId));
        }
        else
        {
            AddIntegrationEvent(new UserDeactivatedEvent(Id, DateTime.UtcNow, executedByUserId));
        }

        audit.SetCreator(executedByUserId);
        AddIntegrationEvent(new AuditLogedEvent(audit));
        MarkUpdated();

        return Done.Default;
    }

    /// <summary>
    /// Toggles the user's ability to post comments on the platform and tracks the exact timestamp.
    /// </summary>
    /// <param name="isDisabled">The desired restriction state indicator for posting comments.</param>
    /// <param name="executedByUserId">The unique identifier of the user performing this action.</param>
    /// <returns>A result indicating success (Done).</returns>
    public ResultOf<Done> SetCommentingStatus(bool isDisabled, Guid executedByUserId)
    {
        if (Status.IsCommentingDisabled == isDisabled)
        {
            return Done.Default;
        }

        var audit = AuditLog.Create(
            originalState: this,
            action: AuditActionType.Update,
            editedEntityName: NameOfUser,
            customEntityId: Id.ToString()
        );

        Status = new AccountStatus(
            Status.IsActive,
            isDisabled,
            isDisabled ? DateTime.UtcNow : null,
            Status.IsBlocked,
            Status.BlockedAt);

        AddIntegrationEvent(new UserCommentingStatusChangedEvent(
            UserId: Id,
            IsCommentingDisabled: isDisabled,
            Timestamp: DateTime.UtcNow,
            ChangedBy: executedByUserId));

        audit.SetCreator(executedByUserId);
        AddIntegrationEvent(new AuditLogedEvent(audit));
        MarkUpdated();

        return Done.Default;
    }

    /// <summary>
    /// Blocks or unblocks the user account, handling its activation state and tracking the block timestamp.
    /// </summary>
    /// <param name="isBlocked">The desired block state status indicator.</param>
    /// <param name="executedByUserId">The unique identifier of the user performing this action.</param>
    /// <returns>A result indicating success (Done).</returns>
    public ResultOf<Done> SetBlockStatus(bool isBlocked, Guid? executedByUserId = null)
    {
        if (Status.IsBlocked == isBlocked)
        {
            return Done.Default;
        }

        var audit = AuditLog.Create(
            originalState: this,
            action: AuditActionType.Update,
            editedEntityName: NameOfUser,
            customEntityId: Id.ToString()
        );

        Status = new AccountStatus(
            !isBlocked,
            Status.IsCommentingDisabled,
            Status.CommentingDisabledAt,
            isBlocked,
            isBlocked ? DateTime.UtcNow : null);

        if (isBlocked)
        {
            AddIntegrationEvent(new UserBlockedEvent(Id, DateTime.UtcNow, executedByUserId));
        }
        else
        {
            AddIntegrationEvent(new UserUnblockedEvent(Id, DateTime.UtcNow, executedByUserId));
        }

        audit.SetCreator(executedByUserId);
        AddIntegrationEvent(new AuditLogedEvent(audit));
        MarkUpdated();

        return Done.Default;
    }
    public ResultOf<Done> SetActivationStatus(bool isActive, Guid executedByUserId)
    {
        if (Status.IsActive == isActive)
        {
            return Done.Default;
        }

        if (Status.IsBlocked)
            return UserErrors.CannotActivateBlockedAccount;

        var audit = AuditLog.Create(
            originalState: this,
            action: AuditActionType.Update,
            editedEntityName: NameOfUser,
            customEntityId: Id.ToString()
        );

        Status = new AccountStatus(
            isActive,
            Status.IsCommentingDisabled,
            Status.CommentingDisabledAt,
            false,
            null);

        if (isActive)
        {
            AddIntegrationEvent(new UserActivatedEvent(Id, DateTime.UtcNow, executedByUserId));
        }
        else
        {
            AddIntegrationEvent(new UserDeactivatedEvent(Id, DateTime.UtcNow, executedByUserId));
        }

        audit.SetCreator(executedByUserId);
        AddIntegrationEvent(new AuditLogedEvent(audit));
        MarkUpdated();

        return Done.Default;
    }


    #endregion
    public void MarkEmailFound()
    {
        AddDomainEvent(new UserEmailFoundEvent(this));
    }


}
