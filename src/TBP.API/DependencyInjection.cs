using System.Text.Json.Serialization;
using TBP.API.Services;
using TBP.Application.Common.Interfaces;

namespace TBP.API
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddPresentation(this IServiceCollection services)
		{
			services.AddControllerWithJsonConfiguration()
				.AddIdentityInfrastructure()
				.AddSignalR();
			return services;
		}
		private static IServiceCollection AddControllerWithJsonConfiguration(this IServiceCollection services)
		{
			services.AddControllers().AddJsonOptions(opts =>
			opts.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull);
			return services;
		}

		private static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services)
		{
			services.AddScoped<IUser, CurrentUser>();
			services.AddHttpContextAccessor();
			return services;
		}
	}
}
