using DocumentApproval.BLL.Services.Classes;
using DocumentApproval.BLL.Services.Interfaces;
using DocumentApproval.BLL.Settings;
using DocumentApproval.DAL.Data.DbContexts;
using DocumentApproval.DAL.Data.Entities;
using DocumentApproval.DAL.Repositories.Classes;
using DocumentApproval.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

namespace DocumentApproval.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services,IConfiguration configuration)
        {
            var connectionString =configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("DefaultConnection is missing.");
            }

            services.AddDbContext<ApplicationDbContext>(
                options =>
                {
                    options.UseSqlServer(connectionString);
                });

            services.AddScoped<IDocumentRepository,DocumentRepository>();

            return services;
        }

        public static IServiceCollection AddApplicationIdentity(this IServiceCollection services)
        {
            services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;

                options.User.RequireUniqueEmail = true;

                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;

                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(5);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

            return services;
        }

        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services,IConfiguration configuration)
        {
            var section = configuration.GetSection(JwtSettings.SectionName);

            var jwtSettings = section.Get<JwtSettings>()
                ?? throw new InvalidOperationException("JWT settings are missing.");

            if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey) ||
                Encoding.UTF8.GetByteCount(
                    jwtSettings.SecretKey) < 32)
            {
                throw new InvalidOperationException("JWT SecretKey must contain at least 32 bytes.");
            }

            if (string.IsNullOrWhiteSpace(jwtSettings.Issuer) ||
                string.IsNullOrWhiteSpace(jwtSettings.Audience) ||
                jwtSettings.ExpirationMinutes <= 0)
            {
                throw new InvalidOperationException("JWT configuration is invalid.");
            }

            services.Configure<JwtSettings>(section);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = jwtSettings.Issuer,

                        ValidAudience = jwtSettings.Audience,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    jwtSettings.SecretKey)),

                        ValidAlgorithms =
                        [
                            SecurityAlgorithms.HmacSha256
                        ],

                        NameClaimType = "name",
                        RoleClaimType = "role",

                        ClockSkew = TimeSpan.Zero
                    };
            });

            services.AddAuthorization();

            return services;
        }

        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IJwtTokenService, JwtTokenService>();

            services.AddScoped<IDocumentService, DocumentService>();
            services.AddScoped<IFileStorageService, FileStorageService>();
            return services;
        }

        public static IServiceCollection AddFrontendCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy(
                    "AngularClient",
                    policy =>
                    {
                        policy
                            .WithOrigins(
                                "http://localhost:4200")
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                    });
            });

            return services;
        }

        public static IServiceCollection AddFileStorage(this IServiceCollection services,IConfiguration configuration,string contentRootPath)
        {
            services.AddOptions<FileStorageSettings>()
                .Bind(configuration.GetSection(
                    FileStorageSettings.SectionName))
                .PostConfigure(options =>
                {
                    options.RootPath = Path.GetFullPath(
                        options.RootPath,
                        contentRootPath);
                })
                .Validate(
                    options => options.MaxFileSizeBytes > 0
                        && options.MaxFileSizeBytes <= 50 * 1024 * 1024,
                    "Invalid maximum file size.")
                .ValidateOnStart();

            return services;
        }

        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Document Approval API",
                    Version = "v1",
                    Description = "GeoEnergy Technical Document Approval Workflow"
                });

                options.AddSecurityDefinition("Bearer",
                    new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description = "Enter your JWT access token."
                    });

                options.AddSecurityRequirement(document =>
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference(
                            "Bearer", document)] = []
                    });
            });

            return services;
        }

    }
}
