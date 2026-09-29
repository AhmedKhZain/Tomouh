using MongoDB.Bson.Serialization.Attributes;
using System.Security.Cryptography;
using System.Text.Json.Serialization;
using Tomouh.Shared.Contracts.Auth;
using Tomouh.Shared.Kernel.BaseTypes;
using Tomouh.Shared.Kernel.Enums;

namespace Tomouh.Auth.Domain.Entities;

/// <summary>
/// Represents an asymmetric ECDSA signing key pair used to sign and validate JWTs.
/// </summary>
public class JwtKey : AggregateRoot
{
    public string KeyId { get; private set; } = null!;
    public string PrivateKeyPem { get; private set; } = null!;
    public string PublicKeyPem { get; private set; } = null!;
    public DateTime ExpiresAt { get; private set; }
    public bool IsActive { get; private set; }

    private JwtKey() { }

    [BsonConstructor]
    [JsonConstructor]
    private JwtKey(
        Guid id,
        string keyId,
        string privateKeyPem,
        string publicKeyPem,
        DateTime createdAt,
        DateTime expiresAt,
        bool isActive,
        Guid? createdBy)
        : base(id, createdBy)
    {
        Id = id;
        KeyId = keyId;
        PrivateKeyPem = privateKeyPem;
        PublicKeyPem = publicKeyPem;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
        IsActive = isActive;
    }

    /// <summary>
    /// The algorithm every key handled by this service is used with.
    /// </summary>
    public const string Algorithm = JwtAlgorithms.EcdsaSha256;

    /// <summary>
    /// Generates a new ECDSA P-256 key pair and wraps it in an active JwtKey aggregate.
    /// </summary>
    public static JwtKey Create(string keyId, TimeSpan lifetime)
    {
        using var ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var privateKeyPem = ecdsa.ExportPkcs8PrivateKeyPem();
        var publicKeyPem = ecdsa.ExportSubjectPublicKeyInfoPem();

        var now = DateTime.UtcNow;
        var key = new JwtKey(
            Guid.NewGuid(),
            keyId,
            privateKeyPem,
            publicKeyPem,
            now,
            now.Add(lifetime),
            isActive: true,
            createdBy: null);

        key.AddIntegrationEvent(new JwtKeyRotatedIntegrationEvent(
            key.KeyId,
            key.PublicKeyPem,
            Algorithm,
            ActivatedAt: now,
            ExpiresAt: key.ExpiresAt));

        return key;
    }

    /// <summary>
    /// Deactivates the key so it is no longer used for signing new tokens.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
    }
}