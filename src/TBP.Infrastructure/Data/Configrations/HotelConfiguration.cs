using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TBP.Domain.Entities.Hotel;

namespace TBP.Infrastructure.Data.Configrations
{
	public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
	{
		public void Configure(EntityTypeBuilder<Hotel> builder)
		{
			builder.HasKey(c => c.Id).IsClustered(false);
			builder.Property(c => c.Id).ValueGeneratedNever();

			builder
			.Property(hotel => hotel.Name)
			.IsRequired()
			.HasMaxLength(50);

			builder
				.Property(hotel => hotel.Rating)
				.IsRequired()
				.HasColumnType("decimal(18,2)");

			builder
				.Property(hotel => hotel.StreetAddress)
				.IsRequired()
				.HasMaxLength(50);

			builder
				.Property(hotel => hotel.Description)
				.IsRequired()
				.HasMaxLength(100);

			builder
				.Property(hotel => hotel.PhoneNumber)
				.IsRequired()
				.HasMaxLength(20);

			builder
				.Property(hotel => hotel.FloorsNumber)
				.IsRequired();


			builder.ToTable(h => h.HasCheckConstraint("CK_RatingRange", "[Rating] >= 0 and [Rating] <= 5"));
		}
	}
}
