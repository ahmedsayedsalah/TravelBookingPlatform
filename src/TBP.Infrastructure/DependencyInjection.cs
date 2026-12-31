using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TBP.Application.Common.Interfaces;
using TBP.Infrastructure.Data;
using TBP.Infrastructure.Data.Interceptors;
using TBP.Infrastructure.Identity;

namespace TBP.Infrastructure
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
		{
			var connectionString = configuration.GetConnectionString("default");
			ArgumentNullException.ThrowIfNull(connectionString);

			services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();

			services.AddDbContext<AppDbContext>((sp, opts) =>
			{
				opts.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
				opts.UseSqlServer(connectionString);
			});


			services.AddScoped<IAppDbContext>(i => i.GetRequiredService<AppDbContext>());


			services.AddIdentityCore<AppUser>(opts =>
			{
				opts.Password.RequiredLength = 6;
				opts.Password.RequireDigit = false;
				opts.Password.RequireNonAlphanumeric = false;
				opts.Password.RequireUppercase = false;
				opts.Password.RequireLowercase = false;
				opts.Password.RequiredUniqueChars = 1;
				opts.SignIn.RequireConfirmedAccount = false;
			}).AddRoles<IdentityRole<Guid>>()
			.AddEntityFrameworkStores<AppDbContext>();

			services.AddScoped<ApplicationDbContextInitialiser>();

			services.AddHybridCache(options => options.DefaultEntryOptions = new HybridCacheEntryOptions
			{
				Expiration = TimeSpan.FromMinutes(10), // L2, L3
				LocalCacheExpiration = TimeSpan.FromSeconds(30), // L1
			});

			return services;
		}
	}
}
