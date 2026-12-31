using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBP.Application.Common.Models
{
	public class PageData
	{
		public int PageNumber { get; init; }
		public int PageSize { get; init; }
		public int TotalPages { get; init; }
		public int TotalCount { get; init; }
		public PageData(int pageNumber,int pageSize,int totalCount)
		{
			PageNumber=pageNumber;
			PageSize=pageSize;
			TotalCount=totalCount;
			TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);
		}
	}
}
