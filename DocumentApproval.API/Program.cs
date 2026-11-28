using DocumentApproval.API.Extensions;
using DocumentApproval.API.Middlewares;
using DocumentApproval.DAL.Data.DataSeeding;
using DocumentApproval.DAL.Data.DbContexts;
using DocumentApproval.DAL.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using DocumentApproval.API.DataSeeding;
using DocumentApproval.BLL.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(
                namingPolicy: null,
                allowIntegerValues: false));
    }); builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerDocumentation();

builder.Services.AddDataAccess(
    builder.Configuration);

builder.Services.AddApplicationIdentity();

builder.Services.AddJwtAuthentication(
    builder.Configuration);

builder.Services.AddBusinessServices();

builder.Services.AddFileStorage(
    builder.Configuration,
    builder.Environment.ContentRootPath);

builder.Services.AddFrontendCors();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("AngularClient");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var services = scope.ServiceProvider;

    var dbContext = services
        .GetRequiredService<ApplicationDbContext>();

    await dbContext.Database.MigrateAsync();

    if (app.Configuration.GetValue<bool>("SeedDemoUsers"))
    {
        var userManager = services
            .GetRequiredService<UserManager<ApplicationUser>>();

        var roleManager = services
            .GetRequiredService<RoleManager<IdentityRole>>();

        var demoPassword =
            app.Configuration["DemoUsers:Password"];

        if (string.IsNullOrWhiteSpace(demoPassword))
        {
            throw new InvalidOperationException(
                "DemoUsers:Password is missing.");
        }

        await IdentitySeeder.SeedAsync(
            userManager,
            roleManager,
            demoPassword);
    }

    if (app.Configuration.GetValue<bool>("SeedDemoDocuments"))
    {
        var userManager = services
            .GetRequiredService<UserManager<ApplicationUser>>();

        string[] requiredUsers =
        [
            "USR-001",
            "USR-002",
            "USR-003"
        ];

        foreach (var userId in requiredUsers)
        {
            if (await userManager.FindByIdAsync(userId) is null)
            {
                throw new InvalidOperationException(
                    $"Required demo user {userId} does not exist.");
            }
        }

        var documentService = services
            .GetRequiredService<IDocumentService>();

        var logger = services
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("DocumentSeeder");

        var seedDirectory = Path.Combine(
            app.Environment.ContentRootPath,
            "SeedDocuments");

        await DocumentSeeder.SeedAsync(
            documentService,
            seedDirectory,
            logger);
    }
}

app.Run();
