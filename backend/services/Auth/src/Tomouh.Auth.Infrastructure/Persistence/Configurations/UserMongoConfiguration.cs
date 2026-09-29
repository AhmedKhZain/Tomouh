using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using System.Reflection;
using Tomouh.Auth.Domain.Entities;
using Tomouh.Auth.Domain.ValueObjects;
using Tomouh.Shared.Infrastructure.Features.Persistence;
using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Auth.Infrastructure.Persistence.Configurations;

public class UserMongoConfiguration : IMongoMappingConfiguration
{
    public static void Configure()
    {
        BsonSerializer.TryRegisterSerializer(typeof(AccountMetadataType), new EnumSerializer<AccountMetadataType>(BsonType.String));

        RegisterBaseMaps();

        if (!BsonClassMap.IsClassMapRegistered(typeof(AccountMetadata)))
            BsonClassMap.RegisterClassMap<AccountMetadata>(cm =>
            {
                cm.AutoMap();
                cm.GetMemberMap(x => x.Key)?.SetElementName("key");
                cm.GetMemberMap(x => x.Value)?.SetElementName("value");
                cm.GetMemberMap(x => x.IsPublic)?.SetElementName("isPublic");
                cm.GetMemberMap(x => x.MetadataType)?.SetElementName("metadataType");
                cm.GetMemberMap(x => x.CreatedAt)?.SetElementName("createdAt");
                ConfigureCreator(cm, new MemberInfo[]
                {
                    typeof(AccountMetadata).GetProperty(nameof(AccountMetadata.Key))!,
                    typeof(AccountMetadata).GetProperty(nameof(AccountMetadata.Value))!,
                    typeof(AccountMetadata).GetProperty(nameof(AccountMetadata.IsPublic))!,
                    typeof(AccountMetadata).GetProperty(nameof(AccountMetadata.CreatedAt))!,
                    typeof(AccountMetadata).GetProperty(nameof(AccountMetadata.MetadataType))!
                });
            });

        if (!BsonClassMap.IsClassMapRegistered(typeof(AccountPrivacy)))
            BsonClassMap.RegisterClassMap<AccountPrivacy>(cm =>
            {
                cm.AutoMap();
                cm.UnmapProperty(x => x.PrivateFields);
                cm.MapMember(GetField<AccountPrivacy>("_privateFields")).SetElementName("privateFields");
                ConfigureCreator(cm, new MemberInfo[]
                {
                    GetField<AccountPrivacy>("_privateFields")
                });
            });

        if (!BsonClassMap.IsClassMapRegistered(typeof(ExternalLogin)))
            BsonClassMap.RegisterClassMap<ExternalLogin>(cm =>
            {
                cm.AutoMap();
                cm.GetMemberMap(x => x.Provider)?.SetElementName("provider");
                cm.GetMemberMap(x => x.SubjectId)?.SetElementName("subjectId");
                cm.GetMemberMap(x => x.LinkedAt)?.SetElementName("linkedAt");
                ConfigureCreator(cm, new MemberInfo[]
                {
                    typeof(ExternalLogin).GetProperty(nameof(ExternalLogin.Provider))!,
                    typeof(ExternalLogin).GetProperty(nameof(ExternalLogin.SubjectId))!,
                    typeof(ExternalLogin).GetProperty(nameof(ExternalLogin.LinkedAt))!
                });
            });

        if (!BsonClassMap.IsClassMapRegistered(typeof(Name)))
            BsonClassMap.RegisterClassMap<Name>(cm =>
            {
                cm.AutoMap();
                cm.GetMemberMap(x => x.ShowName)?.SetElementName("showName");
                cm.GetMemberMap(x => x.FirstName)?.SetElementName("firstName");
                cm.GetMemberMap(x => x.LastName)?.SetElementName("lastName");
                ConfigureCreator(cm, new MemberInfo[]
                {
                    typeof(Name).GetProperty(nameof(Name.ShowName))!,
                    typeof(Name).GetProperty(nameof(Name.FirstName))!,
                    typeof(Name).GetProperty(nameof(Name.LastName))!
                });
            });

        if (!BsonClassMap.IsClassMapRegistered(typeof(EmailStatus)))
            BsonClassMap.RegisterClassMap<EmailStatus>(cm =>
            {
                cm.AutoMap();
                cm.GetMemberMap(x => x.Email)?.SetElementName("email");
                cm.GetMemberMap(x => x.IsEmailConfirmed)?.SetElementName("isEmailConfirmed");
                cm.GetMemberMap(x => x.ConfirmedAt)?.SetElementName("confirmedAt");
                ConfigureCreator(cm, new MemberInfo[]
                {
                    typeof(EmailStatus).GetProperty(nameof(EmailStatus.Email))!,
                    typeof(EmailStatus).GetProperty(nameof(EmailStatus.IsEmailConfirmed))!,
                    typeof(EmailStatus).GetProperty(nameof(EmailStatus.ConfirmedAt))!
                });
            });

        if (!BsonClassMap.IsClassMapRegistered(typeof(TFAStatus)))
            BsonClassMap.RegisterClassMap<TFAStatus>(cm =>
            {
                cm.AutoMap();
                cm.GetMemberMap(x => x.IsTFAEnabled)?.SetElementName("isTFAEnabled");
                cm.GetMemberMap(x => x.TFAEnabledAt)?.SetElementName("tfaEnabledAt");
                ConfigureCreator(cm, new MemberInfo[]
                {
                    typeof(TFAStatus).GetProperty(nameof(TFAStatus.IsTFAEnabled))!,
                    typeof(TFAStatus).GetProperty(nameof(TFAStatus.TFAEnabledAt))!
                });
            });

        if (!BsonClassMap.IsClassMapRegistered(typeof(AccountStatus)))
            BsonClassMap.RegisterClassMap<AccountStatus>(cm =>
            {
                cm.AutoMap();
                cm.GetMemberMap(x => x.IsActive)?.SetElementName("isActive");
                cm.GetMemberMap(x => x.IsCommentingDisabled)?.SetElementName("isCommentingDisabled");
                cm.GetMemberMap(x => x.CommentingDisabledAt)?.SetElementName("commentingDisabledAt");
                cm.GetMemberMap(x => x.IsBlocked)?.SetElementName("isBlocked");
                cm.GetMemberMap(x => x.BlockedAt)?.SetElementName("blockedAt");
                ConfigureCreator(cm, new MemberInfo[]
                {
                    typeof(AccountStatus).GetProperty(nameof(AccountStatus.IsActive))!,
                    typeof(AccountStatus).GetProperty(nameof(AccountStatus.IsCommentingDisabled))!,
                    typeof(AccountStatus).GetProperty(nameof(AccountStatus.CommentingDisabledAt))!,
                    typeof(AccountStatus).GetProperty(nameof(AccountStatus.IsBlocked))!,
                    typeof(AccountStatus).GetProperty(nameof(AccountStatus.BlockedAt))!
                });
            });

        if (!BsonClassMap.IsClassMapRegistered(typeof(User)))
            BsonClassMap.RegisterClassMap<User>(cm =>
            {
                cm.AutoMap();
                cm.MapMember(GetField<User>("_passwordHash")).SetElementName("passwordHash");
                cm.MapMember(GetField<User>("_roles")).SetElementName("roles");
                cm.MapMember(GetField<User>("_externalLogins")).SetElementName("externalLogins");
                cm.MapMember(GetField<User>("_metadata")).SetElementName("metadata");
                cm.MapMember(GetField<User>("_permissions")).SetElementName("permissions");
                cm.GetMemberMap(x => x.Name)?.SetElementName("name");
                cm.GetMemberMap(x => x.MainEmail)?.SetElementName("mainEmail");
                cm.GetMemberMap(x => x.TFA)?.SetElementName("tfa");
                cm.GetMemberMap(x => x.Status)?.SetElementName("status");
                cm.GetMemberMap(x => x.ProfilePhotoPath)?.SetElementName("profilePhotoPath");
                cm.GetMemberMap(x => x.Privacy)?.SetElementName("privacy");
                ConfigureCreator(cm, new MemberInfo[]
                {
                    typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!,
                    typeof(User).GetProperty(nameof(User.Name))!,
                    typeof(User).GetProperty(nameof(User.MainEmail))!,
                    typeof(User).GetProperty(nameof(User.TFA))!,
                    typeof(User).GetProperty(nameof(User.Status))!,
                    GetField<User>("_passwordHash"),
                    GetField<User>("_roles"),
                    GetField<User>("_externalLogins"),
                    typeof(User).GetProperty(nameof(User.ProfilePhotoPath))!,
                    typeof(User).GetProperty(nameof(User.Privacy))!,
                    GetField<User>("_metadata"),
                    GetField<User>("_permissions"),
                    typeof(AuditableEntity).GetProperty(nameof(AuditableEntity.LastUpdate))!,
                    typeof(BaseEntity).GetProperty(nameof(BaseEntity.CreatedAt))!,
                    typeof(BaseEntity).GetProperty(nameof(BaseEntity.CreatedBy))!
                });
            });
    }

    public static async Task RegisterIndexesAsync(IMongoDatabase database, CancellationToken cancellationToken = default)
    {
        await MigrateLegacyProfilesAsync(database, cancellationToken);

        var usersCollection = database.GetCollection<User>("Auth.Users");

        var externalLoginKeys = Builders<User>.IndexKeys
            .Ascending("externalLogins.provider")
            .Ascending("externalLogins.subjectId");
        var externalLoginIndexOptions = new CreateIndexOptions
        {
            Name = "IX_Users_ExternalLogins_Provider_SubjectId",
            Unique = true,
            Sparse = true
        };
        var externalLoginIndexModel = new CreateIndexModel<User>(externalLoginKeys, externalLoginIndexOptions);

        var emailKeys = Builders<User>.IndexKeys.Ascending("mainEmail.email");
        var emailIndexOptions = new CreateIndexOptions
        {
            Name = "IX_Users_Email",
            Unique = true
        };
        var emailIndexModel = new CreateIndexModel<User>(emailKeys, emailIndexOptions);

        var roleKeys = Builders<User>.IndexKeys.Ascending("roles");
        var roleIndexOptions = new CreateIndexOptions
        {
            Name = "IX_Users_Roles"
        };
        var roleIndexModel = new CreateIndexModel<User>(roleKeys, roleIndexOptions);

        // Fetch existing index names
        using var cursor = await usersCollection.Indexes.ListAsync(cancellationToken);
        var existingIndexes = await cursor.ToListAsync(cancellationToken);
        var existingIndexNames = existingIndexes.Select(idx => idx["name"].AsString).ToHashSet(StringComparer.Ordinal);

        var indexesToCreate = new List<CreateIndexModel<User>>();

        if (!existingIndexNames.Contains(externalLoginIndexOptions.Name))
        {
            indexesToCreate.Add(externalLoginIndexModel);
        }

        if (!existingIndexNames.Contains(emailIndexOptions.Name))
        {
            indexesToCreate.Add(emailIndexModel);
        }

        if (!existingIndexNames.Contains(roleIndexOptions.Name))
        {
            indexesToCreate.Add(roleIndexModel);
        }

        if (indexesToCreate.Count > 0)
        {
            await usersCollection.Indexes.CreateManyAsync(
                indexesToCreate,
                cancellationToken
            );
        }
    }

    /// <summary>
    /// Converts documents written before profiles were removed: the profile role names become the
    /// user's roles array and the legacy 'profiles' field is dropped. The account privacy setting is
    /// initialized to "everything public" when it is missing.
    /// </summary>
    private static async Task MigrateLegacyProfilesAsync(IMongoDatabase database, CancellationToken cancellationToken)
    {
        var legacyUsers = database.GetCollection<BsonDocument>("Auth.Users");
        var filter = Builders<BsonDocument>.Filter.Exists("profiles");

        var pipeline = new BsonDocumentStagePipelineDefinition<BsonDocument, BsonDocument>(
        [
            BsonDocument.Parse(
                "{ $set: { roles: { $ifNull: [\"$roles\", \"$profiles.role\"] }, " +
                "privacy: { $ifNull: [\"$privacy\", { privateFields: [] }] } } }"),
            BsonDocument.Parse("{ $unset: \"profiles\" }")
        ]);

        await legacyUsers.UpdateManyAsync(filter, pipeline, cancellationToken: cancellationToken);
    }

    private static void RegisterBaseMaps()
    {
        if (!BsonClassMap.IsClassMapRegistered(typeof(BaseEntity)))
            BsonClassMap.RegisterClassMap<BaseEntity>(cm =>
            {
                cm.AutoMap();
                var id = cm.GetMemberMap(x => x.Id);
                id?.SetElementName("_id");
                if (id is not null)
                    cm.SetIdMember(id);
                cm.GetMemberMap(x => x.CreatedBy)?.SetElementName("createdBy");
                cm.GetMemberMap(x => x.CreatedAt)?.SetElementName("createdAt");
                cm.GetMemberMap(x => x.IsDeleted)?.SetElementName("isDeleted");
            });

        if (!BsonClassMap.IsClassMapRegistered(typeof(AuditableEntity)))
            BsonClassMap.RegisterClassMap<AuditableEntity>(cm =>
            {
                cm.AutoMap();
                cm.GetMemberMap(x => x.LastUpdate)?.SetElementName("lastUpdate");
            });
    }

    private static void ConfigureCreator<TClass>(BsonClassMap<TClass> cm, MemberInfo[] arguments)
    {
        var creator = cm.CreatorMaps.FirstOrDefault();
        if (creator is null)
        {
            var ctor = typeof(TClass).GetConstructors(BindingFlags.Instance | BindingFlags.Public)
                .FirstOrDefault()
                ?? typeof(TClass).GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic)
                    .FirstOrDefault();
            if (ctor is not null)
                creator = cm.MapConstructor(ctor);
        }
        creator?.SetArguments(arguments);
    }

    private static FieldInfo GetField<T>(string name)
        => typeof(T).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!;
}
