using System.Security.Claims;
using TBP.Application.Common.Interfaces;

namespace TBP.API.Services
{
	public class CurrentUser : IUser
	{
		private readonly IHttpContextAccessor contextAccessor;

		public CurrentUser(IHttpContextAccessor contextAccessor)
		{
			this.contextAccessor = contextAccessor;
		}
		public string? Id => contextAccessor?.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
	}
}
