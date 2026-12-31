using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TBP.Domain.Entities.Owner;

namespace TBP.Infrastructure.Data.Configrations
{
	public class OwnerConfiguration : IEntityTypeConfiguration<Owner>
	{
		public void Configure(EntityTypeBuilder<Owner> builder)
		{
			builder.HasKey(o => o.Id).IsClustered(false);
			builder.Property(o => o.Id).ValueGeneratedNever();

			builder.Property(o => o.FirstName).HasMaxLength(50).IsRequired();
			builder.Property(o => o.LastName).HasMaxLength(50).IsRequired();
			builder.Property(o => o.PhoneNumber).HasMaxLength(20).IsRequired();
			builder.Property(o => o.Email).HasMaxLength(100).IsRequired();
			builder.Navigation(h => h.Hotels)
				.UsePropertyAccessMode(PropertyAccessMode.PreferField);
		}
	}
}
