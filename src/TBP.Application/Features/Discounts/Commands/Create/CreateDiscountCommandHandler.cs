using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Cities.Commands.Create;
using TBP.Application.Features.Cities.Dtos;
using TBP.Application.Features.Discounts.Dtos;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.City;
using TBP.Domain.Entities.Discounts;

namespace TBP.Application.Features.Discounts.Commands.Create
{
	public class CreateDiscountCommandHandler
	(
	IAppDbContext context,
	ILogger<CreateDiscountCommandHandler> logger,
	HybridCache cach,
	IMapper mapper
	) : IRequestHandler<CreateDiscountCommand, Result<DiscountDto>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<CreateDiscountCommandHandler> logger = logger;
		private readonly HybridCache cach = cach;
		private readonly IMapper mapper = mapper;

		public async Task<Result<DiscountDto>> Handle(CreateDiscountCommand request, CancellationToken ct)
		{
			var hasOverlappingDiscount = await context.Discounts.AnyAsync(
			d => d.RoomTypeId == request.RoomTypeId
				 && d.FromDate <= request.EndDate
				 && d.EndDate >= request.FromDate,
			ct);

			if (hasOverlappingDiscount)
			{
				logger.LogWarning(
					"Discount creation aborted. Overlapping discount for RoomType '{RoomTypeId}' ({FromDate} - {EndDate}).",
					request.RoomTypeId,
					request.FromDate,
					request.EndDate);

				return DiscountErrors.OverlappingDiscount; // عدّلها حسب اسم الخطأ عندك
			}
			var result = Discount.Create(Guid.NewGuid()
				,request.RoomTypeId,request.DiscountPercentage,request.FromDate
				,request.EndDate);

			if (result.IsError)
			{
				return result.Errors;
			}
			context.Discounts.Add(result.Value);
			await context.SaveChangesAsync(ct);
			await cach.RemoveByTagAsync("discount", ct);
			logger.LogInformation("Discount created successfully. Id: {DiscountId}", result.Value.Id);
			return mapper.Map<DiscountDto>(result.Value);
		}
	}
}
