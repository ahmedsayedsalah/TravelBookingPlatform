using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Cities.Dtos;
using TBP.Application.Features.Cities.Queries.GetById;
using TBP.Application.Features.Discounts.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Discounts.Queries.GetById
{
	public class GetDiscountByIdQueryHandler
	(
	IAppDbContext context,
	ILogger<GetDiscountByIdQueryHandler> logger,
	IMapper mapper
	) : IRequestHandler<GetDiscountByIdQuery, Result<DiscountDto>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<GetDiscountByIdQueryHandler> logger = logger;
		private readonly IMapper mapper = mapper;

		public async Task<Result<DiscountDto>> Handle(GetDiscountByIdQuery request, CancellationToken cancellationToken)
		{
			var discount = await context.Discounts.FirstOrDefaultAsync(c => c.Id == request.Id);

			if (discount is null)
			{

			}
			return mapper.Map<DiscountDto>(discount);
		}
	}
}
