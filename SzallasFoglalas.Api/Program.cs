using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SzallasFoglalas.Api.Data;
using SzallasFoglalas.Api.Middleware;
using SzallasFoglalas.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<RoomTypeService>();
builder.Services.AddScoped<RoomService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<GuestService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<ReviewService>();

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    SeedData.Load(db);
}

app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // A Swagger felület a főcímen (http://localhost:5083) jelenik meg.
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Szállásfoglalási rendszer");
        options.RoutePrefix = string.Empty;
    });
}

app.MapControllers();

app.Run();
