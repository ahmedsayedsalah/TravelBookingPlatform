using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using TBP.Application.Common.Behaviours;

namespace TBP.Application
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddApplication(this IServiceCollection services)
		{
			services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
			services.AddMediatR(opts =>
			{
				
				opts.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
				// todo: validation behaviour
				opts.AddOpenBehavior(typeof(ValidationBehaviour<,>));
				opts.AddOpenBehavior(typeof(CachingBehavior<,>));
			});

			services.AddAutoMapper(Assembly.GetExecutingAssembly());
			return services;
		}
	}
}
