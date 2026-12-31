using Microsoft.EntityFrameworkCore;
using TBP.Domain.Entities.Bookings;
using TBP.Domain.Entities.City;
using TBP.Domain.Entities.Discounts;
using TBP.Domain.Entities.Hotel;
using TBP.Domain.Entities.Owner;
using TBP.Domain.Entities.RoomAmentitiesDom;

namespace TBP.Application.Common.Interfaces
{
	public interface IAppDbContext
	{
		public DbSet<City> Cities { get; }
		public DbSet<Hotel> Hotels { get; }
		public DbSet<Owner> Owners { get; }
		public DbSet<RoomType> RoomTypes { get; }
		public DbSet<RoomAmentities> RoomAmentities { get; }
		public DbSet<Discount> Discounts { get; }
		public DbSet<Room> Rooms { get; }
		public DbSet<Booking> Bookings { get; }
		Task<int> SaveChangesAsync(CancellationToken ct);
	}
}
