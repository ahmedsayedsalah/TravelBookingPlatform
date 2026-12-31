using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Domain.Entities.Bookings;
using TBP.Infrastructure.Identity;

namespace TBP.Infrastructure.Data.Configrations
{
	public class BookingConfiguration : IEntityTypeConfiguration<Booking>
	{
		public void Configure(EntityTypeBuilder<Booking> builder)
		{
			builder.HasKey(c => c.Id).IsClustered(false);
			builder.Property(c => c.Id).ValueGeneratedNever();

			builder
				.HasOne<Room>()
				.WithMany()
				.IsRequired()
				.HasForeignKey(booking => booking.RoomId)
				.OnDelete(DeleteBehavior.Cascade);

			builder
				.HasOne<AppUser>()
				.WithMany()
				.IsRequired()
				.HasForeignKey(booking => booking.AppUserId)
				.OnDelete(DeleteBehavior.Cascade);

			builder
				.Property(booking => booking.CheckInDate)
				.IsRequired();

			builder
				.Property(booking => booking.CheckOutDate)
				.IsRequired();

			builder
				.Property(booking => booking.Price)
				.IsRequired();
		}
	}
}
