using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Discounts.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Discounts.Queries.GetRoomTypeDiscounts
{
	public class GetRoomTypeDiscountsQueryHandler
		(
		IAppDbContext context,
		IMapper mapper
		) : IRequestHandler<GetRoomTypeDiscountsQuery, Result<List<DiscountDto>>>
	{
		private readonly IAppDbContext context = context;
		private readonly IMapper mapper = mapper;

		public async Task<Result<List<DiscountDto>>> Handle(GetRoomTypeDiscountsQuery request, CancellationToken cancellationToken)
		{
			var dicounts=await context.Discounts.Where
				(d=> d.RoomTypeId== request.RoomTypeId).ToListAsync();

			return mapper.Map<List<DiscountDto>>(dicounts);
		}
	}
}
