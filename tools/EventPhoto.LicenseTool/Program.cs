// EventPhoto.LicenseTool
//
// Internal/admin-only CLI for issuing PixBridge license keys.
// Reuses the exact EcdsaLicenseKeyService / FingerprintService implementations registered
// by AddInfrastructureServices, so the key format can never drift from what the API validates.
//
// Asymmetric signing: the private key (Licensing:PrivateKeyPem) must only ever exist in THIS
// tool's own appsettings.Local.json (gitignored) — never in a customer deployment. Customer
// deployments only need the public key (Licensing:PublicKeyPem) to validate keys.
//
// This tool is NEVER shipped to customers. It is run by PixBridge operators/support staff only.
//
// Usage:
//   dotnet run -- generate-keypair
//   dotnet run -- generate --plan Premium --days 365 --email studio@example.com [--bind] [--installation-id <guid>]
//   dotnet run -- show-installation
//   dotnet run -- decode --key PXBR-2-...
//
using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Application.Common.Models;
using EventPhoto.Domain.Enums;
using EventPhoto.Domain.Interfaces;
using EventPhoto.Infrastructure.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true)
    .AddJsonFile("appsettings.Local.json", optional: true)
    .AddEnvironmentVariables()
    .Build();

var services = new ServiceCollection();
services.AddSingleton<IConfiguration>(configuration);
services.AddLogging(b => b.AddConsole().SetMinimumLevel(LogLevel.Warning));
services.AddInfrastructureServices(configuration);
await using var provider = services.BuildServiceProvider();

if (args.Length == 0)
{
    PrintUsage();
    return 1;
}

try
{
    switch (args[0])
    {
        case "generate-keypair":
            return GenerateKeyPair();
        case "generate":
            return await GenerateAsync(provider, args);
        case "show-installation":
            return await ShowInstallationAsync(provider);
        case "decode":
            return Decode(provider, args);
        default:
            PrintUsage();
            return 1;
    }
}
catch (Exception ex)
{
    Console.Error.WriteLine($"ERROR: {ex.Message}");
    return 1;
}

static void PrintUsage()
{
    Console.WriteLine("""
        EventPhoto.LicenseTool — internal/admin license key generator

        Commands:
          generate-keypair       Generates a new ECDSA P-256 key pair and prints both PEMs.
                                  Put PrivateKeyPem ONLY in this tool's appsettings.Local.json.
                                  Put PublicKeyPem in every deployment's appsettings.json (safe to ship).
          generate --plan <Trial|ExtendedTrial|Professional|Premium> --days <n> --email <studioEmail> [--bind] [--installation-id <guid>]
          show-installation
          decode --key <licenseKey>

        Options:
          --bind                 Bind the generated license to an installation id.
                                  Uses this machine's registry entry unless --installation-id is given.
          --installation-id      Explicit InstallationId (obtained from the customer via 'show-installation'
                                  run on their deployment) to bind to, instead of the local machine's.
        """);
}

static int GenerateKeyPair()
{
    using var ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    var privatePem = ecdsa.ExportECPrivateKeyPem();
    var publicPem  = ecdsa.ExportSubjectPublicKeyInfoPem();

    Console.WriteLine();
    Console.WriteLine("── PRIVATE KEY — keep ONLY in this tool's appsettings.Local.json. NEVER ship it. ──");
    Console.WriteLine(privatePem);
    Console.WriteLine("── PUBLIC KEY — ship in every deployment's appsettings.json (safe to commit). ──");
    Console.WriteLine(publicPem);
    return 0;
}

static string RequireArg(string[] args, string name)
{
    for (var i = 0; i < args.Length - 1; i++)
    {
        if (args[i] == name)
            return args[i + 1];
    }
    throw new ArgumentException($"Missing required argument: {name}");
}

static string? OptionalArg(string[] args, string name)
{
    for (var i = 0; i < args.Length - 1; i++)
    {
        if (args[i] == name)
            return args[i + 1];
    }
    return null;
}

static bool HasFlag(string[] args, string name) => args.Contains(name);

static async Task<int> GenerateAsync(ServiceProvider provider, string[] args)
{
    var planArg  = RequireArg(args, "--plan");
    var daysArg  = RequireArg(args, "--days");
    var email    = RequireArg(args, "--email");
    var bind     = HasFlag(args, "--bind");
    var installationIdArg = OptionalArg(args, "--installation-id");

    if (!Enum.TryParse<SubscriptionPlan>(planArg, ignoreCase: true, out var plan))
    {
        Console.Error.WriteLine($"Invalid plan '{planArg}'. Valid values: {string.Join(", ", Enum.GetNames<SubscriptionPlan>())}");
        return 1;
    }

    if (!int.TryParse(daysArg, out var days) || days <= 0)
    {
        Console.Error.WriteLine("--days must be a positive integer.");
        return 1;
    }

    Guid? boundInstallationId = null;
    if (installationIdArg is not null)
    {
        boundInstallationId = Guid.Parse(installationIdArg);
    }
    else if (bind)
    {
        using var scope = provider.CreateScope();
        var registryRepo = scope.ServiceProvider.GetRequiredService<IInstallationRegistryRepository>();
        var registry = await registryRepo.GetAsync();
        if (registry is null)
        {
            Console.Error.WriteLine(
                "No InstallationRegistry found on this database. The target deployment must boot at least " +
                "once (so its registry row is created) before a bound license can be issued for it. " +
                "Alternatively pass --installation-id <guid> obtained from the customer via 'show-installation'.");
            return 1;
        }
        boundInstallationId = registry.InstallationId;
    }

    var payload = new LicensePayload
    {
        LicenseId           = Guid.NewGuid(),
        Plan                = plan,
        DurationDays        = days,
        IssuedAtUtc         = DateTimeOffset.UtcNow,
        IssuedTo            = email,
        BoundInstallationId = boundInstallationId,
        SignatureVersion    = 2,
    };

    var licenseKeyService = provider.GetRequiredService<ILicenseKeyService>();
    var key = licenseKeyService.GenerateLicense(payload);

    Console.WriteLine();
    Console.WriteLine($"License Id:      {payload.LicenseId}");
    Console.WriteLine($"Plan:            {payload.Plan}");
    Console.WriteLine($"Duration:        {payload.DurationDays} days");
    Console.WriteLine($"Issued To:       {payload.IssuedTo}");
    Console.WriteLine($"Bound To:        {(boundInstallationId is null ? "(not bound — works on any installation)" : boundInstallationId)}");
    Console.WriteLine();
    Console.WriteLine("License Key:");
    Console.WriteLine(key);
    Console.WriteLine();
    return 0;
}

static async Task<int> ShowInstallationAsync(ServiceProvider provider)
{
    using var scope = provider.CreateScope();
    var registryRepo = scope.ServiceProvider.GetRequiredService<IInstallationRegistryRepository>();
    var registry = await registryRepo.GetAsync();
    if (registry is null)
    {
        Console.Error.WriteLine("No InstallationRegistry row found on this database — has the API booted at least once against it?");
        return 1;
    }

    Console.WriteLine($"InstallationId:         {registry.InstallationId}");
    Console.WriteLine($"MachineFingerprintHash: {registry.MachineFingerprintHash}");
    Console.WriteLine($"CreatedAtUtc:           {registry.CreatedAtUtc:O}");
    Console.WriteLine($"LastValidatedAtUtc:     {registry.LastValidatedAtUtc:O}");
    return 0;
}

static int Decode(ServiceProvider provider, string[] args)
{
    var key = RequireArg(args, "--key");
    var licenseKeyService = provider.GetRequiredService<ILicenseKeyService>();
    var payload = licenseKeyService.ValidateAndDecode(key);
    if (payload is null)
    {
        Console.Error.WriteLine("Key failed signature validation (invalid, tampered, or public key mismatch).");
        var decodedOnly = licenseKeyService.DecodeOnly(key);
        if (decodedOnly is not null)
        {
            Console.WriteLine("Decoded WITHOUT signature verification (diagnostics only — do not trust):");
            PrintPayload(decodedOnly);
        }
        return 1;
    }

    Console.WriteLine("Key is VALID.");
    PrintPayload(payload);
    return 0;
}

static void PrintPayload(LicensePayload payload)
{
    Console.WriteLine($"  LicenseId:           {payload.LicenseId}");
    Console.WriteLine($"  Plan:                {payload.Plan}");
    Console.WriteLine($"  DurationDays:        {payload.DurationDays}");
    Console.WriteLine($"  IssuedAtUtc:         {payload.IssuedAtUtc:O}");
    Console.WriteLine($"  IssuedTo:            {payload.IssuedTo}");
    Console.WriteLine($"  BoundInstallationId: {payload.BoundInstallationId}");
}
