using AuthServer.Data;
using AuthServer.Workers;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------------
// 1. Core services
// -------------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "AuthServer", Version = "v1" });

    options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.OAuth2,
        Flows = new OpenApiOAuthFlows
        {
            AuthorizationCode = new OpenApiOAuthFlow
            {
                AuthorizationUrl = new Uri("/connect/authorize", UriKind.Relative),
                TokenUrl = new Uri("/connect/token", UriKind.Relative),
                Scopes = new Dictionary<string, string>
                {
                    ["openid"]  = "OpenID Connect",
                    ["profile"] = "Profile information",
                    ["email"]   = "Email address",
                    ["api"]     = "API access"
                }
            }
        }
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "oauth2"
                }
            },
            new[] { "openid", "profile", "email", "api" }
        }
    });
});

// -------------------------------------------------------
// 2. EF Core + SQL Server
// -------------------------------------------------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

    // Register OpenIddict entity mappings within this DbContext.
    options.UseOpenIddict();
});

// -------------------------------------------------------
// 3. OpenIddict
// -------------------------------------------------------
builder.Services.AddOpenIddict()

    // Core — managers, stores, and entity abstractions
    .AddCore(options =>
    {
        options.UseEntityFrameworkCore()
               .UseDbContext<ApplicationDbContext>();
    })

    // Server — Authorization Code + PKCE endpoints
    .AddServer(options =>
    {
        options.SetAuthorizationEndpointUris("/connect/authorize")
               .SetTokenEndpointUris("/connect/token");

        options.AllowAuthorizationCodeFlow()
               .RequireProofKeyForCodeExchange();

        // Development-only auto-generated certificates.
        // Replace with real certificates (AddCertificate / AddEphemeralSigningKey) in production.
        options.AddDevelopmentEncryptionCertificate()
               .AddDevelopmentSigningCertificate();

        options.UseAspNetCore()
               .EnableAuthorizationEndpointPassthrough()
               .EnableTokenEndpointPassthrough();
    })

    // Validation — validates tokens on protected API endpoints in this same process
    .AddValidation(options =>
    {
        options.UseLocalServer();
        options.UseAspNetCore();
    });

// -------------------------------------------------------
// 4. Authentication + Authorization
// -------------------------------------------------------
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

// Seed the database with a test client and scope on startup
builder.Services.AddHostedService<SeedWorker>();

// -------------------------------------------------------
// 5. Build + HTTP pipeline
// -------------------------------------------------------
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "AuthServer v1");
        options.OAuthClientId("postman-client");
        options.OAuthUsePkce();
        options.OAuthScopes("openid", "profile", "email", "api");
    });
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
