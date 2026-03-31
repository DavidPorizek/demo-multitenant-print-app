using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using PrintApp.Api.Data;
using PrintApp.Api.Repository;
using PrintApp.Api.Service;
using PrintApp.Api.Tenant;
using PrintApp.Api.Web.Error;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:8080");

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var message = context.ModelState.Values
            .SelectMany(x => x.Errors)
            .Select(x => x.ErrorMessage)
            .FirstOrDefault() ?? "Validation failed.";

        return new BadRequestObjectResult(new ErrorResponse
        {
            Code = "VALIDATION_ERROR",
            Message = message
        });
    };
});
builder.Services.AddOpenApi();
builder.Services.AddDbContext<PrintAppDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped<TenantContext>();
builder.Services.AddScoped<TenantRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<PrinterRepository>();
builder.Services.AddScoped<PrintJobRepository>();
builder.Services.AddScoped<JobService>();

var app = builder.Build();

app.UseMiddleware<ApiExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<TenantMiddleware>();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<PrintAppDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
    await DbSeeder.SeedAsync(dbContext);
}

await app.RunAsync();
