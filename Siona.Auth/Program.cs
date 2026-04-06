using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;
using Serilog;
using Siona.Auth.Data.Context;
using Siona.Auth.Data.Repositories.Implementations;
using Siona.Auth.Data.Repositories.Interfaces;
using Siona.Auth.Mappings;
using Siona.Auth.Middleware;
using Siona.Auth.Models.Configurations;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Services.Implementations;
using Siona.Auth.Services.Interfaces;
using Siona.Auth.Validations;


var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
	.WriteTo.Console()
	.WriteTo.File("Logs/audit-log.txt", rollingInterval: RollingInterval.Day)
	.Enrich.FromLogContext()
	.CreateLogger();

builder.Host.UseSerilog();

// DB Context
builder.Services.AddDbContext<AuthDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), sqlOptions =>
	{
		sqlOptions.EnableRetryOnFailure(
			maxRetryCount: 5,
			maxRetryDelay: TimeSpan.FromSeconds(10),
			errorNumbersToAdd: null);
	}));

// MicrosoftGraph
builder.Services.Configure<MicrosoftGraphOptions>(
	builder.Configuration.GetSection("MicrosoftGraph"));

// Mapster

var config = MapsterConfiguration.RegisterMappings();

builder.Services.AddSingleton(config);
builder.Services.AddScoped<IMapper, ServiceMapper>();
;

// FluentValidation 
builder.Services.AddScoped<IValidator<LogoutDto>, LogoutDtoValidator>();
builder.Services.AddScoped<IValidator<SessionDto>, SessionDtoValidator>();
builder.Services.AddScoped<IValidator<UserDto>, UserDtoValidator>();

// Azure AD Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

// Authorization policies
builder.Services.AddAuthorizationBuilder()
							 // Authorization policies
							 .AddPolicy("AuditReader", policy => policy.RequireRole("AuditReader"))
							 // Authorization policies
							 .AddPolicy("AuditWriter", policy => policy.RequireRole("AuditWriter"));

// Dependency Injection
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAuditService, AuditService>();

// CORS configuration dinámica desde appsettings.json
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowFrontend", policy =>
	{
		policy.WithOrigins(allowedOrigins ?? [])
			  .AllowAnyHeader()
			  .AllowAnyMethod()
			  .AllowCredentials();
	});
});

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient<IGraphUserService, GraphUserService>();
builder.Services.AddHttpContextAccessor();

// Swagger + JWT Auth
builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new() { Title = "Siona.Auth API", Version = "v1"});
	c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		Name = "Authorization",
		Type = SecuritySchemeType.ApiKey,
		Scheme = "Bearer",
		BearerFormat = "JWT",
		In = ParameterLocation.Header,
		Description = "Ingrese 'Bearer' seguido de su token JWT."
	});
	c.AddSecurityRequirement(new OpenApiSecurityRequirement
	{
		{
			new OpenApiSecurityScheme
			{
				Reference = new OpenApiReference
				{
					Type = ReferenceType.SecurityScheme,
					Id = "Bearer"
				}
			},
			Array.Empty<string>()
		}
	});
});

var app = builder.Build();

// Middleware
app.UseMiddleware<SessionTimeoutMiddleware>();

// Swagger
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

// Seguridad
app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();

// Rutas
app.MapControllers();
app.Run();
