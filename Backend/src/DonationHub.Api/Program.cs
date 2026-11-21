using DonationHub.Api;
using DonationHub.Application;
using DonationHub.Application.Common.Options;
using DonationHub.Infrastructure;
using DonationHub.Infrastructure.Identity.Jwt;
using DonationHub.Infrastructure.Persistence.Seed;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddPresentation(builder.Configuration)
    .AddApplicationServices()
    .AddInfrastructureServices(builder.Configuration);
    

var app = builder.Build();

// Validate Options before Database Seeding.:
_ = app.Services.GetRequiredService<IOptions<JwtOptions>>().Value;
_ = app.Services.GetRequiredService<IOptions<DonationOptions>>().Value;
_ = app.Services.GetRequiredService<IOptions<SeedAdminOptions>>().Value;
_ = app.Services.GetRequiredService<IOptions<DevelopmentSeedOptions>>().Value;

await using (var scope = app.Services.CreateAsyncScope())
{
    var databaseSeeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await databaseSeeder.SeedAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().WithDocumentPerVersion();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("DonationHub API");

        var descriptions = app.DescribeApiVersions();

        for (var i = 0; i < descriptions.Count; i++)
        {
            var description = descriptions[i];

            options.AddDocument(
                description.GroupName,
                description.GroupName,
                isDefault: i == descriptions.Count - 1);
        }
    });
}

//Custom for the order of Midllewares:
app.UseCoreMiddlewares(builder.Configuration);

app.MapControllers();
app.MapStaticAssets();


await app.RunAsync();
