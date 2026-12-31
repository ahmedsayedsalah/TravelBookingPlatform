using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Domain.Entities.City;
using TBP.Domain.Entities.Discounts;

namespace TBP.Infrastructure.Data.Configrations
{
	public class DiscountConfiguration : IEntityTypeConfiguration<Discount>
	{
		public void Configure(EntityTypeBuilder<Discount> builder)
		{
			builder.HasKey(c => c.Id).IsClustered(false);
			builder.Property(c => c.Id).ValueGeneratedNever();

			builder.Property(c => c.RoomTypeId).IsRequired();

			builder.Property(c => c.DiscountPercentage)
				.HasColumnType("decimal(18,2)").IsRequired();

			builder.Property(c => c.FromDate).IsRequired();
			builder.Property(c => c.EndDate).IsRequired();


		}
	}
}
