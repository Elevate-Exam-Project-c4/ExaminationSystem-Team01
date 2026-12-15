using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Jobs;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery;
using exam_system.Features.Diplomas.Common;
using exam_system.Infrastructure;
using exam_system.Infrastructure.RateLimiting;
using exam_system.Infrastructure.Security;
using exam_system.Persistence;
using FluentValidation;
using MediatR;
using exam_system.Persistence.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApiRateLimiting();
builder.Services.AddEndpointsApiExplorer();

var jwt = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()!;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt.SigningKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddSwaggerGen(o =>
{
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });

    o.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] = new List<string>()
    });
});

builder.Services.AddMediatR(Assembly.GetExecutingAssembly());
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

#region finalizeop
builder.Services.AddOptions<AttemptFinalizerSettings>()
.Bind(builder.Configuration.GetSection(AttemptFinalizerSettings.SectionName))
.Validate(o => o.SweepIntervalSeconds is > 0 and <= 3600,
"AttemptFinalizer:SweepIntervalSeconds must be between 1 and 3600 seconds.")
.Validate(o => o.BatchSize is > 0 and <= 1000,
"AttemptFinalizer:BatchSize must be between 1 and 1000 attempts per sweep.")
.Validate(o => o.WarnAfterFailures is > 0 and <= 100,
"AttemptFinalizer:WarnAfterFailures must be between 1 and 100 failed tries before it starts warning.")
.Validate(o => o.MaxRetryBackoffMinutes is > 0 and <= 1440,
"AttemptFinalizer:MaxRetryBackoffMinutes must be between 1 and 1440 minutes.")
.ValidateOnStart();

#endregion

builder.Services.AddHostedService<AttemptDeadlineFinalizerJob>();

var app = builder.Build();

await AppDbContextSeed.SeedAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();