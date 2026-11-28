using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Common;
using EventPhoto.Domain.Enums;
using EventPhoto.Domain.Exceptions;
using EventPhoto.Domain.Interfaces;
using MediatR;

namespace EventPhoto.Application.Subscription.Commands;

/// <summary>Activates the studio subscription with a valid license key.</summary>
public sealed record ActivateSubscriptionCommand(
    string LicenseKey,
    string StudioEmail) : IRequest<Result>;

/// <summary>Handles <see cref="ActivateSubscriptionCommand"/>.</summary>
public sealed class ActivateSubscriptionCommandHandler(
    ISubscriptionRepository repository,
    ILicenseKeyService licenseKeyService,
    IFingerprintService fingerprintService,
    IInstallationRegistryRepository installationRegistryRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ActivateSubscriptionCommand, Result>
{
    public async Task<Result> Handle(
        ActivateSubscriptionCommand request,
        CancellationToken cancellationToken)
    {
        // Compute machine fingerprint and fetch installation identity BEFORE validating the key,
        // so a bound license is checked against this installation's id during the same validation
        // pass that verifies the HMAC signature (prevents a bound key from activating elsewhere).
        var fingerprintHash   = fingerprintService.ComputeHash();
        var registry          = await installationRegistryRepository.GetAsync(cancellationToken);
        var installationId    = registry?.InstallationId;

        // Validate and decode the license key — plan and duration come from the key payload,
        // never from the client request. This eliminates the "client sends ExpiresAt" security hole.
        var payload = licenseKeyService.ValidateAndDecode(request.LicenseKey, installationId);
        if (payload is null)
            return Result.Failure("Invalid or tampered license key. Please contact support.");

        var sub = await repository.GetOrCreateTrialAsync(cancellationToken);

        try
        {
            sub.Activate(
                request.LicenseKey,
                request.StudioEmail,
                payload.Plan,
                payload.DurationDays,
                installationId,
                fingerprintHash,
                integrityHash: null); // integrity hash computed below, once Activate has set the final fields
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }

        // Tamper-detection hash over the now-authoritative subscription fields, keyed by this
        // installation's own local secret — independent of the license signing key pair (see
        // ILicenseKeyService.ComputeIntegrityHash docs). Recomputed at every startup
        // (AppDbContextSeeder) and compared against this value.
        var keyMaterial = registry is not null
            ? $"{registry.InstallationId}:{registry.MachineFingerprintHash}"
            : string.Empty;
        var integrityHash = licenseKeyService.ComputeIntegrityHash(
            sub.Id, sub.Plan, sub.ExpiresAt, sub.MaxEvents, sub.MaxUsersPerStudio, keyMaterial);
        sub.SetIntegrityHash(integrityHash);

        await repository.UpdateAsync(sub, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
