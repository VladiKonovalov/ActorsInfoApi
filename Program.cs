using ActorIAPI.Authentication;
using ActorIAPI.Data;
using ActorIAPI.Providers;
using ActorIAPI.Repositories;
using ActorIAPI.Services;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Actor IMDb API",
        Version = "v1",
        Description = "A RESTful API for managing actor information from IMDb and other providers"
    });

    // Add JWT Bearer token support in Swagger UI
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Configure Authentication
builder.Services.AddAuthentication("Bearer")
    .AddCustomBearerToken("Bearer");

builder.Services.AddAuthorization();

// Register Data Layer (Singleton for in-memory database)
builder.Services.AddSingleton<IInMemoryDb, InMemoryDb>();

// Register Repository Layer (Scoped)
builder.Services.AddScoped<IActorRepository, ActorRepository>();

// Register Provider Scrapers (Scoped)
builder.Services.AddScoped<IProviderScraper, IMDbScraper>();
builder.Services.AddScoped<IProviderScraper, RottenTomatoesScraper>();

// Register Service Layer (Scoped)
builder.Services.AddScoped<IActorService, ActorService>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
// Enable Swagger in all environments for easy testing
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Add a root endpoint that provides API information
app.MapGet("/", () => Results.Json(new
{
    message = "Actor IMDb API",
    version = "v1",
    endpoints = new
    {
        swagger = "/swagger",
        actors = "/api/actors",
        actorById = "/api/actors/{id}",
        scrapeActors = "/api/actors/scrape?provider={provider}&url={url}"
    },
    documentation = "Visit /swagger for interactive API documentation",
    authentication = "All endpoints require Bearer token authentication"
})).ExcludeFromDescription();

app.Run();

