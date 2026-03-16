using System.Text;
using back.Api.Endpoints;
using back.Application.Common.Behaviours;
using back.Application.Common.Interfaces;
using back.Application.Processus.Handlers;
using back.Application.Processus.Validators;
using back.Infrastructure.Persistence;
using back.Infrastructure.Services;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ── JSON: enums as strings ─────────────────────────────────────
builder.Services.Configure<JsonOptions>(opts =>
    opts.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// ── Database ──────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IApplicationDbContext>(
    p => p.GetRequiredService<AppDbContext>());

// ── HTTP context (CurrentUserService) ─────────────────────────
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// ── MediatR ───────────────────────────────────────────────────
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(CreateProcessusHandler).Assembly);
    cfg.AddBehavior(typeof(IPipelineBehavior<,>),
                    typeof(ValidationBehaviour<,>));
});

// ── FluentValidation ──────────────────────────────────────────
builder.Services.AddValidatorsFromAssembly(
    typeof(CreateProcessusCommandValidator).Assembly);

// ── CORS ──────────────────────────────────────────────────────
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader()));

// ── JWT Authentication ───────────────────────────────────────
var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opts =>
    {
        opts.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = builder.Configuration["Jwt:Issuer"],
            ValidAudience            = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

// ── OpenAPI ───────────────────────────────────────────────────
builder.Services.AddOpenApi();

var app = builder.Build();

// ── Migrations + Seed ─────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DataSeeder.SeedAsync(db);
}

// ── Exception handler (FluentValidation → 400) ────────────────
app.Use(async (ctx, next) =>
{
    try { await next(ctx); }
    catch (FluentValidation.ValidationException ex)
    {
        ctx.Response.StatusCode = 400;
        await ctx.Response.WriteAsJsonAsync(new
        {
            errors = ex.Errors.Select(e => new
            {
                field   = e.PropertyName,
                message = e.ErrorMessage
            })
        });
    }
    catch (KeyNotFoundException ex)
    {
        ctx.Response.StatusCode = 404;
        await ctx.Response.WriteAsJsonAsync(new { message = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        ctx.Response.StatusCode = 409;
        await ctx.Response.WriteAsJsonAsync(new { message = ex.Message });
    }
});

// ── Middleware ────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// Health check for Render
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

// ── Endpoints ─────────────────────────────────────────────────
app.MapAuth();
app.MapProcessus();
app.MapDocuments();
app.MapProcedures();
app.MapNonConformites();
app.MapActionsCorrectives();
app.MapIndicateurs();
app.MapUtilisateurs();

app.Run();
