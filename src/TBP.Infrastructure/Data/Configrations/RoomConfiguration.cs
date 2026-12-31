using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Domain.Entities.Bookings;
using TBP.Domain.Entities.Discounts;

namespace TBP.Infrastructure.Data.Configrations
{
	public class RoomConfiguration : IEntityTypeConfiguration<Room>
	{
		public void Configure(EntityTypeBuilder<Room> builder)
		{
			builder.HasKey(c => c.Id).IsClustered(false);
			builder.Property(c => c.Id).ValueGeneratedNever();
			builder
				.HasOne<RoomType>()
				.WithMany()
				.HasForeignKey(room => room.RoomTypeId)
				.IsRequired()
				.OnDelete(DeleteBehavior.NoAction);

			builder
				.Property(room => room.Rating)
				.IsRequired()
				.HasDefaultValue(0.0F);

			builder
				.Property(room => room.AdultsCapacity)
				.IsRequired();

			builder
				.Property(room => room.ChildernCapacity)
				.HasDefaultValue(0);

			builder
				.Property(room => room.View)
				.HasMaxLength(100);

			builder.ToTable(room =>
				room
				.HasCheckConstraint
				("CK_Review_RatingRange", "[Rating] >= 0 AND [Rating] <= 5"));
		}
	}
}