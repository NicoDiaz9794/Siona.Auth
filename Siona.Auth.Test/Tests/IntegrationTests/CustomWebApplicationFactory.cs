using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Siona.Auth.Data.Context;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Services.Interfaces;

namespace Siona.Auth.Test.Tests.IntegrationTests
{
	public class CustomWebApplicationFactory : WebApplicationFactory<Program>
	{
		public Mock<IGraphUserService> GraphUserServiceMock { get; } = new();
		public Mock<IAuditService> AuditServiceMock { get; } = new();

		protected override void ConfigureWebHost(IWebHostBuilder builder)
		{
			builder.UseEnvironment("Development");

			builder.ConfigureServices(services =>
			{
				// Remove ALL EF Core and DbContext registrations to avoid dual provider conflict
				var efDescriptors = services.Where(d =>
					d.ServiceType.FullName?.Contains("EntityFramework") == true
					|| d.ServiceType.FullName?.Contains("DbContext") == true
					|| d.ServiceType.FullName?.Contains("SqlServer") == true
					|| d.ServiceType.FullName?.Contains("Relational") == true
					|| d.ServiceType == typeof(DbContextOptions<AuthDbContext>)
					|| d.ServiceType == typeof(DbContextOptions)
					|| d.ServiceType == typeof(AuthDbContext)).ToList();
				foreach (var descriptor in efDescriptors)
					services.Remove(descriptor);

				// Add InMemory DbContext fresh
				services.AddDbContext<AuthDbContext>(options =>
					options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid()));

				// Replace external services with mocks
				var graphDescriptor = services.SingleOrDefault(
					d => d.ServiceType == typeof(IGraphUserService));
				if (graphDescriptor != null) services.Remove(graphDescriptor);
				services.AddScoped(_ => GraphUserServiceMock.Object);

				var auditDescriptor = services.SingleOrDefault(
					d => d.ServiceType == typeof(IAuditService));
				if (auditDescriptor != null) services.Remove(auditDescriptor);
				services.AddScoped(_ => AuditServiceMock.Object);

				// Remove health checks that need real connections
				var healthCheckDescriptors = services.Where(
					d => d.ServiceType.FullName?.Contains("HealthCheck") == true).ToList();
				foreach (var descriptor in healthCheckDescriptors)
					services.Remove(descriptor);
				services.AddHealthChecks();

				// Add test authentication
				services.AddAuthentication("Test")
					.AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", options => { });
			});
		}
	}
}
