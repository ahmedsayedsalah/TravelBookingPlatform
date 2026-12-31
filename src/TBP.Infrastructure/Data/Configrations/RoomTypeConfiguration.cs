using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Domain.Entities.Discounts;

namespace TBP.Infrastructure.Data.Configrations
{
	public class RoomTypeConfiguration : IEntityTypeConfiguration<RoomType>
	{
		public void Configure(EntityTypeBuilder<RoomType> builder)
		{
			builder.HasKey(c => c.Id).IsClustered(false);
			builder.Property(c => c.Id).ValueGeneratedNever();

			builder.HasIndex(c => c.Category);

			builder.Property(c => c.Category).HasMaxLength(50)
				.HasConversion<string>().IsRequired();

			builder.Property(c => c.HotelId).IsRequired();

			builder.Property(c => c.PricePerNight)
				.HasColumnType("decimal(18,2)").IsRequired();

			builder.ToTable(roomType =>
			roomType
			.HasCheckConstraint
			("CK_RoomType_PriceRange", "[PricePerNight] >= 0"));

			builder.Navigation(c => c.Discounts)
				.UsePropertyAccessMode(PropertyAccessMode.Field);

			builder.Navigation(c => c.RoomAmentities)
				.UsePropertyAccessMode(PropertyAccessMode.Field);
		}
	}
}
