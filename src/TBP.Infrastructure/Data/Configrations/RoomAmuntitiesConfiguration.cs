using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Domain.Entities.Discounts;
using TBP.Domain.Entities.RoomAmentitiesDom;

namespace TBP.Infrastructure.Data.Configrations
{
	public class RoomAmuntitiesConfiguration : IEntityTypeConfiguration<RoomAmentities>
	{
		public void Configure(EntityTypeBuilder<RoomAmentities> builder)
		{
			builder.HasKey(c => c.Id).IsClustered(false);
			builder.Property(c => c.Id).ValueGeneratedNever();


			builder.Navigation(c => c.RoomTypes)
				.UsePropertyAccessMode(PropertyAccessMode.Field);
		}
	}
}
