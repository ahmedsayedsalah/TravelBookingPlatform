using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBP.Application.Common.Models
{
	public class PaginatedList<T>
	{
		public IReadOnlyCollection<T>? Items { get; init; }
		public PageData PageData { get; init; }
	}
}
