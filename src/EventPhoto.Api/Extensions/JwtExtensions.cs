using EventPhoto.Application.Common.Interfaces;
using EventPhoto.Domain.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;

namespace EventPhoto.Api.Extensions;

/// <summary>
/// Extension methods for configuring JWT authentication and Swagger security.
/// </summary>
public static class JwtExtensions
{
    /// <summary>
    /// Registers JWT bearer authentication.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var secret = configuration["Jwt:Secret"];
        if (string.IsNullOrWhiteSpace(secret))
        {
            throw new InvalidOperationException(
                "Jwt:Secret is missing or empty. Set it via the 'Jwt__Secret' environment variable or appsettings.Development.json.");
        }

        // A short secret is brute-forceable against HS256. Require at least 32 chars
        // (256 bits); 64+ is recommended (e.g. `openssl rand -base64 48`).
        if (secret.Trim().Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Secret is too short (minimum 32 characters, 64+ recommended). " +
                "Generate a strong secret, e.g. with `openssl rand -base64 48`, and set it via " +
                "the 'Jwt__Secret' environment variable.");
        }
        var issuer = configuration["Jwt:Issuer"] ?? "PixBridge";
        var audience = configuration["Jwt:Audience"] ?? "PixBridgeClients";

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
                    ValidateIssuer = true,
                    ValidIssuer = issuer,
                    ValidateAudience = true,
                    ValidAudience = audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrWhiteSpace(accessToken) && path.StartsWithSegments("/hubs"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    },
                    // Enforces token revocation (logout, password change, deactivation, role
                    // change) for a purely stateless-JWT design with no session table: every
                    // issued token carries the user's TokenVersion at issuance time as the "tv"
                    // claim; if it no longer matches the current database value, the token is
                    // rejected here — before the request reaches any controller or MediatR
                    // handler — so no authenticated endpoint can be bypassed.
                    OnTokenValidated = async context =>
                    {
                        var principal = context.Principal;
                        var userIdClaim = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                        var tvClaim = principal?.FindFirstValue("tv");

                        // Tokens issued before this feature shipped have no "tv" claim — treat
                        // as revoked rather than trusting them indefinitely (forces a one-time
                        // re-login for anyone already signed in when this ships).
                        if (!Guid.TryParse(userIdClaim, out var userId) ||
                            !int.TryParse(tvClaim, out var tokenVersion))
                        {
                            context.Fail("Token is missing required revocation claims.");
                            return;
                        }

                        var cache = context.HttpContext.RequestServices
                            .GetRequiredService<IUserTokenVersionCacheService>();

                        var currentVersion = cache.Get(userId);
                        if (currentVersion is null)
                        {
                            var userRepository = context.HttpContext.RequestServices
                                .GetRequiredService<IUserRepository>();
                            var user = await userRepository.GetByIdAsync(userId, context.HttpContext.RequestAborted);
                            if (user is null)
                            {
                                context.Fail("User no longer exists.");
                                return;
                            }

                            currentVersion = user.TokenVersion;
                            cache.Set(userId, currentVersion.Value);
                        }

                        if (currentVersion.Value != tokenVersion)
                        {
                            context.Fail("Token has been revoked.");
                        }
                    }
                };
            });

        return services;
    }

    /// <summary>
    /// Registers Swagger/OpenAPI generation with JWT bearer security metadata.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "PixBridge API",
                Version = "v1",
                Description = "Offline event photo sharing platform API."
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "Enter a valid JWT bearer token.",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });

            var xmlFile = $"{typeof(Program).Assembly.GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
            }
        });

        return services;
    }
}
