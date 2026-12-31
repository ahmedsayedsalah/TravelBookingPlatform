using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TBP.Application.Common.Interfaces;
using TBP.Domain.Entities;
using TBP.Domain.Entities.Bookings;
using TBP.Domain.Entities.City;
using TBP.Domain.Entities.Discounts;
using TBP.Domain.Entities.Hotel;
using TBP.Domain.Entities.Owner;
using TBP.Domain.Entities.RoomAmentitiesDom;
using TBP.Infrastructure.Identity;

namespace TBP.Infrastructure.Data
{
	public class AppDbContext(DbContextOptions<AppDbContext> options, IMediator mediator)
		: IdentityDbContext<AppUser,IdentityRole<Guid>,Guid>(options), IAppDbContext
	{

		public DbSet<City> Cities => Set<City>();
		public DbSet<Hotel> Hotels => Set<Hotel>();
		public DbSet<Owner> Owners => Set<Owner>();
		public DbSet<RoomType> RoomTypes => Set<RoomType>();
		public DbSet<RoomAmentities> RoomAmentities => Set<RoomAmentities>();
		public DbSet<Discount> Discounts => Set<Discount>();
		public DbSet<Room> Rooms => Set<Room>();
		public DbSet<Booking> Bookings => Set<Booking>();

		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);
			//builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
			builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
		}
		public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			await DispatchDomainEventsAsync(cancellationToken);
			return await base.SaveChangesAsync(cancellationToken);
		}

		private async Task DispatchDomainEventsAsync(CancellationToken ct)
		{
			var domainEentities = ChangeTracker.Entries()
				.Where(e => e.Entity is Entity baseEntity
				&& baseEntity.DomainEvents.Count() != 0)
				.Select(e => (Entity)e.Entity)
				.ToList();

			var domainEvents = domainEentities.
				SelectMany(d => d.DomainEvents).ToList();

			foreach (var domainEvent in domainEvents)
			{
				await mediator.Publish(domainEvent);
			}
			foreach (var domainEntity in domainEentities)
			{
				domainEntity.ClearDomainEvents(ct);
			}

		}
	}
}
