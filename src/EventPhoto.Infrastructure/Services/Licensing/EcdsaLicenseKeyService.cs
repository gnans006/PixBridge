using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Application.Common.Models;
using EventPhoto.Domain.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace EventPhoto.Infrastructure.Services.Licensing;

/// <summary>
/// ECDSA (P-256) license key service — asymmetric signing.
///
/// <para>Key format:</para>
/// <code>PXBR-2-{Base64Url(utf8(json_payload))}-{Base64Url(ECDSA-P256-SHA256(payload_bytes))}</code>
///
/// <para>The private key (<c>Licensing:PrivateKeyPem</c>) is read from configuration only on the
/// vendor's internal signing host (the <c>EventPhoto.LicenseTool</c> console app) and must never be
/// present in a customer deployment's configuration. Every deployed instance only needs the public
/// key (<c>Licensing:PublicKeyPem</c>) to validate keys, so leaking a customer's configuration can
/// never be used to forge licenses for other customers — unlike a shared-secret HMAC scheme.</para>
///
/// <para><see cref="GenerateLicense"/> throws if the private key is absent (fail-closed on
/// generation). <see cref="ValidateAndDecode"/> returns <see langword="null"/> if the public key is
/// absent (fail-closed on validation too — a deployment cannot accept licenses it cannot verify).</para>
/// </summary>
public sealed class EcdsaLicenseKeyService(
    IConfiguration configuration,
    ILogger<EcdsaLicenseKeyService> logger)
    : ILicenseKeyService
{
    private const string KeyPrefix        = "PXBR";
    private const int    SupportedVersion = 2;

    // ── Public API ────────────────────────────────────────────────────────────

    public string GenerateLicense(LicensePayload payload)
    {
        using var ecdsa = LoadPrivateKey()
            ?? throw new InvalidOperationException(
                "License private key is not configured. Set Licensing:PrivateKeyPem on the signing host only.");

        var json         = SerializePayload(payload);
        var payloadBytes = Encoding.UTF8.GetBytes(json);
        var payloadB64   = Base64UrlEncode(payloadBytes);
        var signature    = ecdsa.SignData(payloadBytes, HashAlgorithmName.SHA256);
        var sigB64       = Base64UrlEncode(signature);

        return $"{KeyPrefix}-{SupportedVersion}-{payloadB64}-{sigB64}";
    }

    public LicensePayload? ValidateAndDecode(string licenseKey, Guid? installationId = null)
    {
        if (string.IsNullOrWhiteSpace(licenseKey))
            return null;

        try
        {
            if (!TryParseParts(licenseKey, out var payloadBytes, out var signature))
            {
                logger.LogWarning("LicenseKeyService: invalid key format.");
                return null;
            }

            using var ecdsa = LoadPublicKey();
            if (ecdsa is null)
            {
                logger.LogWarning("LicenseKeyService: public key not configured — cannot validate license.");
                return null;
            }

            if (!ecdsa.VerifyData(payloadBytes, signature, HashAlgorithmName.SHA256))
            {
                logger.LogWarning("LicenseKeyService: signature validation failed — key may be tampered.");
                return null;
            }

            var payload = DeserializePayload(payloadBytes);
            if (payload is null)
                return null;

            // Reject keys issued more than 24 h in the future (clock skew guard)
            if (payload.IssuedAtUtc > DateTimeOffset.UtcNow.AddHours(24))
            {
                logger.LogWarning("LicenseKeyService: key issued_at is more than 24h in the future.");
                return null;
            }

            // Check installation binding
            if (payload.BoundInstallationId.HasValue && installationId.HasValue
                && payload.BoundInstallationId.Value != installationId.Value)
            {
                logger.LogWarning(
                    "LicenseKeyService: key is bound to installation {Bound} but current installation is {Current}.",
                    payload.BoundInstallationId, installationId);
                return null;
            }

            return payload;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "LicenseKeyService: unexpected error during validation.");
            return null;
        }
    }

    public LicensePayload? DecodeOnly(string licenseKey)
    {
        if (string.IsNullOrWhiteSpace(licenseKey))
            return null;

        try
        {
            if (!TryParseParts(licenseKey, out var payloadBytes, out _))
                return null;

            return DeserializePayload(payloadBytes);
        }
        catch (Exception ex)
        {
            logger.LogDebug(ex, "LicenseKeyService: could not decode-only key.");
            return null;
        }
    }

    public string ComputeIntegrityHash(
        Guid subscriptionId,
        SubscriptionPlan plan,
        DateTimeOffset? expiresAt,
        int maxEvents,
        int maxUsersPerStudio,
        string keyMaterial)
    {
        // Deliberately independent of the license signing key pair — see interface docs.
        // keyMaterial is a per-installation secret (InstallationId + MachineFingerprintHash),
        // never the global license signing key, so this never needs to leave the local database.
        if (string.IsNullOrWhiteSpace(keyMaterial))
            return string.Empty;

        var key = SHA256.HashData(Encoding.UTF8.GetBytes(keyMaterial));
        var canonical = string.Join(
            '|',
            subscriptionId.ToString("D"),
            plan.ToString(),
            expiresAt?.ToUnixTimeSeconds().ToString() ?? "null",
            maxEvents.ToString(),
            maxUsersPerStudio.ToString());

        using var hmac = new HMACSHA256(key);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(canonical));
        return Base64UrlEncode(hash);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private ECDsa? LoadPrivateKey()
    {
        var pem = configuration["Licensing:PrivateKeyPem"];
        if (string.IsNullOrWhiteSpace(pem))
            return null;

        var ecdsa = ECDsa.Create();
        ecdsa.ImportFromPem(pem);
        return ecdsa;
    }

    private ECDsa? LoadPublicKey()
    {
        var pem = configuration["Licensing:PublicKeyPem"];
        if (string.IsNullOrWhiteSpace(pem))
            return null;

        var ecdsa = ECDsa.Create();
        ecdsa.ImportFromPem(pem);
        return ecdsa;
    }

    private static bool TryParseParts(string licenseKey, out byte[] payloadBytes, out byte[] signatureBytes)
    {
        payloadBytes   = [];
        signatureBytes = [];

        var parts = licenseKey.Split('-', 4);
        if (parts.Length != 4)
            return false;

        if (parts[0] != KeyPrefix)
            return false;

        if (!int.TryParse(parts[1], out var version) || version != SupportedVersion)
            return false;

        try
        {
            payloadBytes   = Base64UrlDecode(parts[2]);
            signatureBytes = Base64UrlDecode(parts[3]);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string SerializePayload(LicensePayload payload)
    {
        var dto = new PayloadDto
        {
            lid  = payload.LicenseId,
            plan = payload.Plan.ToString(),
            days = payload.DurationDays,
            iat  = payload.IssuedAtUtc.ToUnixTimeSeconds(),
            ito  = payload.IssuedTo,
            iid  = payload.BoundInstallationId,
            sv   = SupportedVersion,
        };
        return JsonSerializer.Serialize(dto);
    }

    private static LicensePayload? DeserializePayload(byte[] bytes)
    {
        var json = Encoding.UTF8.GetString(bytes);
        var dto  = JsonSerializer.Deserialize<PayloadDto>(json);
        if (dto is null)
            return null;

        if (!Enum.TryParse<SubscriptionPlan>(dto.plan, ignoreCase: true, out var plan))
            return null;

        return new LicensePayload
        {
            LicenseId           = dto.lid,
            Plan                = plan,
            DurationDays        = dto.days,
            IssuedAtUtc         = DateTimeOffset.FromUnixTimeSeconds(dto.iat),
            IssuedTo            = dto.ito ?? string.Empty,
            BoundInstallationId = dto.iid,
            SignatureVersion    = dto.sv,
        };
    }

    private static string Base64UrlEncode(byte[] bytes)
        => Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

    private static byte[] Base64UrlDecode(string s)
    {
        var padded = s.Replace('-', '+').Replace('_', '/');
        switch (padded.Length % 4)
        {
            case 2: padded += "=="; break;
            case 3: padded += "=";  break;
        }
        return Convert.FromBase64String(padded);
    }

    // ── Internal DTO (keep compact for key size) ──────────────────────────────

    private sealed class PayloadDto
    {
        public Guid    lid  { get; set; }
        public string? plan { get; set; }
        public int     days { get; set; }
        public long    iat  { get; set; }
        public string? ito  { get; set; }
        public Guid?   iid  { get; set; }
        public int     sv   { get; set; }
    }
}
