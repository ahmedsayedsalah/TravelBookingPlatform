using Microsoft.AspNetCore.Identity;
using TBP.Domain.Entities.Bookings;
using TBP.Domain.Entities.Hotel;

namespace TBP.Infrastructure.Identity
{
	public class AppUser : IdentityUser<Guid>
	{
		//private readonly List<Booking> _bookings = new();
		//public IEnumerable<Booking> Bookings => _bookings.AsReadOnly();
	}
}
