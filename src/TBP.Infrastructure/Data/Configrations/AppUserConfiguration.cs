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
	public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
	{
		public void Configure(EntityTypeBuilder<AppUser> builder)
		{
			//builder.HasMany(u => u.Bookings)
			//	.WithOne()
			//	.IsRequired()
			//	.OnDelete(DeleteBehavior.Cascade);

			//builder.Navigation(b => b.Bookings)
			//	.UsePropertyAccessMode(PropertyAccessMode.Field);
		}
	}
}
