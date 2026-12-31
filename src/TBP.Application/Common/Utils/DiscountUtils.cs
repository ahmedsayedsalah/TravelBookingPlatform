using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Domain.Entities.Discounts;

namespace TBP.Infrastructure.Utils
{
	public static class DiscountUtils
	{
		public static decimal GetActiveDiscount(IEnumerable<Discount> discounts)
		{
			var today = DateTimeOffset.Now.Date;

			var activeDiscount = discounts.FirstOrDefault(d =>
				d.FromDate.Date <= today &&
				d.EndDate.Date >= today);

			return activeDiscount?.DiscountPercentage ?? 0m;
		}
	}
}
