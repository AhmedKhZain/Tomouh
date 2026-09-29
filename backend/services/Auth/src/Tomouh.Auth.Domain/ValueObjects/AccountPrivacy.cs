using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;
using Tomouh.Auth.Domain.Enums;
using Tomouh.Shared.Kernel.BaseTypes;

namespace Tomouh.Auth.Domain.ValueObjects;

/// <summary>
/// Stores the set of account fields the owner has marked as private.
/// Field names are defined by <see cref="AccountFields"/>; an empty set means the whole account is public.
/// </summary>
[BsonIgnoreExtraElements]
public class AccountPrivacy : ValueObject
{
    private HashSet<string> _privateFields;

    public IReadOnlyCollection<string> PrivateFields => _privateFields;

    [JsonConstructor]
    [BsonConstructor]
    public AccountPrivacy(IReadOnlyCollection<string>? privateFields = null)
    {
        _privateFields = privateFields is null
            ? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            : new HashSet<string>(
                privateFields.Where(AccountFields.IsValid).Select(AccountFields.Normalize),
                StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// A privacy setting where every field is public.
    /// </summary>
    public static AccountPrivacy Public => new();

    public bool IsPublic(string field) => !_privateFields.Contains(field);

    public bool IsPrivate(string field) => _privateFields.Contains(field);

    /// <summary>
    /// Returns a new privacy setting with the requested field visibility applied.
    /// </summary>
    public AccountPrivacy WithVisibility(string field, bool isPublic)
    {
        var normalized = AccountFields.Normalize(field);
        var next = new HashSet<string>(_privateFields, StringComparer.OrdinalIgnoreCase);

        if (isPublic)
            next.Remove(normalized);
        else
            next.Add(normalized);

        return new AccountPrivacy(next);
    }

    public override bool Equals(ValueObject? other)
        => other is AccountPrivacy privacy && _privateFields.SetEquals(privacy._privateFields);

    public override int GetHashCode()
        => _privateFields.Aggregate(0, (hash, field) => HashCode.Combine(hash, field.ToLowerInvariant()));
}
