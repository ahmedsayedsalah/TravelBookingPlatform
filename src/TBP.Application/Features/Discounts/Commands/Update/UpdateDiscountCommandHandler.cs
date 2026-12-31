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
using TBP.Application.Features.Cities.Commands.Update;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Discounts;

namespace TBP.Application.Features.Discounts.Commands.Update
{
	public class UpdateDiscountCommandHandler
	(
	IAppDbContext context,
	ILogger<UpdateDiscountCommandHandler> logger,
	HybridCache cach,
	IMapper mapper
	) : IRequestHandler<UpdateDiscountCommand, Result<Updated>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<UpdateDiscountCommandHandler> logger = logger;
		private readonly HybridCache cach = cach;
		private readonly IMapper mapper = mapper;

		public async Task<Result<Updated>> Handle(UpdateDiscountCommand request, CancellationToken ct)
		{
			var existing = await context.Discounts
				.FirstOrDefaultAsync(c => c.Id == request.Id);

			if (existing is null)
			{
				logger.LogWarning("Discount update aborted. Discount with Id '{DiscountId}' was not found.", request.Id);

				return DiscountErrors.NotFound;
			}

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

			var result = existing.Update(request.RoomTypeId
				,request.DiscountPercentage,request.FromDate,request.EndDate);

			await context.SaveChangesAsync(ct);
			await cach.RemoveByTagAsync("discount", ct);
			logger.LogInformation("Discount updated successfully. Id: {DiscountId}", request.Id);
			return Result.Updated;
		}
	}
}
