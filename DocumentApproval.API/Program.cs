using DocumentApproval.API.Extensions;
using DocumentApproval.API.Middlewares;
using DocumentApproval.DAL.Data.DataSeeding;
using DocumentApproval.DAL.Data.DbContexts;
using DocumentApproval.DAL.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocumentation();

builder.Services.AddDataAccess(
    builder.Configuration);

builder.Services.AddApplicationIdentity();

builder.Services.AddJwtAuthentication(
    builder.Configuration);

builder.Services.AddBusinessServices();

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
            .GetRequiredService<
                UserManager<ApplicationUser>>();

        var roleManager = services
            .GetRequiredService<
                RoleManager<IdentityRole>>();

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
}

app.Run();
