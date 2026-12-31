using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TBP.Domain.Entities.City;

namespace TBP.Infrastructure.Data.Configrations
{
	public class CityConfiguration : IEntityTypeConfiguration<City>
	{
		public void Configure(EntityTypeBuilder<City> builder)
		{
			builder.HasKey(c => c.Id).IsClustered(false);
			builder.Property(c => c.Id).ValueGeneratedNever();

			builder
		   .Property(city => city.Name)
		   .IsRequired()
		   .HasMaxLength(100);

			builder
				.Property(owner => owner.CountryCode)
				.IsRequired()
				.HasMaxLength(3);

			builder
				.Property(hotel => hotel.PostCode)
				.IsRequired()
				.HasMaxLength(10);

			builder
				.Property(owner => owner.CountryName)
				.IsRequired()
				.HasMaxLength(100);

			builder.HasMany(c => c.Hotels)
				.WithOne().HasForeignKey(c => c.CityId);

			builder.Navigation(c => c.Hotels)
				.UsePropertyAccessMode(PropertyAccessMode.Field);
		}
	}
}
