using EventPhoto.Application.Common.Models;
using EventPhoto.Domain.Enums;

namespace EventPhoto.Application.Common.Interfaces;

/// <summary>
/// ECDSA (P-256) license key generation and validation service.
///
/// <para>Key format: <c>PXBR-{Version}-{Base64Url(payload)}-{Base64Url(ECDSA signature)}</c></para>
///
/// <para>Uses asymmetric signing: the private key (<c>Licensing:PrivateKeyPem</c>) is held ONLY by
/// the vendor's internal license-generation tool and must never ship with a customer deployment.
/// Every deployed instance only needs the public key (<c>Licensing:PublicKeyPem</c>) to validate
/// keys — so a leaked/compromised customer installation can never be used to forge new licenses
/// for other customers (unlike a shared-secret HMAC scheme).</para>
///
/// <para>Consumers must treat a <see langword="null"/> return from
/// <see cref="ValidateAndDecode"/> as a hard rejection — do not fall through.</para>
/// </summary>
public interface ILicenseKeyService
{
    /// <summary>
    /// Generates a new signed license key string from the given payload.
    /// Requires the private key to be configured — for internal/admin tooling use only,
    /// never exposed to end-users or deployed with the customer-facing API.
    /// </summary>
    string GenerateLicense(LicensePayload payload);

    /// <summary>
    /// Validates the ECDSA signature (using only the public key), optional installation binding,
    /// and returns the decoded payload. Returns <see langword="null"/> if the key is invalid,
    /// tampered, issued in the future beyond the clock-skew tolerance, or bound to a different
    /// installation.
    /// </summary>
    LicensePayload? ValidateAndDecode(string licenseKey, Guid? installationId = null);

    /// <summary>
    /// Decodes the payload WITHOUT signature validation.
    /// Use ONLY for display or diagnostics — never for enforcement decisions.
    /// </summary>
    LicensePayload? DecodeOnly(string licenseKey);

    /// <summary>
    /// Computes a local tamper-detection hash over the subscription's own authoritative fields,
    /// keyed by <paramref name="keyMaterial"/> — a per-installation secret derived from this
    /// deployment's own <c>InstallationRegistry</c> (InstallationId + MachineFingerprintHash),
    /// never the global license-signing key. This makes integrity checking fully independent of
    /// licensing configuration: it works even when no signing/public key is configured, and a
    /// leaked global signing key can never be used to forge a passing integrity hash for someone
    /// else's database.
    /// Recomputed at every startup and compared against the stored value to detect direct
    /// database modification (e.g. an operator manually editing <c>plan</c>/<c>expires_at</c>).
    /// Returns an empty string if <paramref name="keyMaterial"/> is empty (check is then skipped).
    /// </summary>
    string ComputeIntegrityHash(
        Guid subscriptionId,
        SubscriptionPlan plan,
        DateTimeOffset? expiresAt,
        int maxEvents,
        int maxUsersPerStudio,
        string keyMaterial);
}
