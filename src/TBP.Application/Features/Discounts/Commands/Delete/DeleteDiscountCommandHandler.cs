using MediatR;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Discounts;

namespace TBP.Application.Features.Discounts.Commands.Delete
{
	public class DeleteDiscountCommandHandler
		(
		IAppDbContext context,
		ILogger<DeleteDiscountCommand> logger,
		HybridCache cache
		) : IRequestHandler<DeleteDiscountCommand, Result<Deleted>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<DeleteDiscountCommand> logger = logger;
		private readonly HybridCache cache = cache;

		public async Task<Result<Deleted>> Handle(DeleteDiscountCommand request, CancellationToken cancellationToken)
		{
			var discount= await context.Discounts.FindAsync(request.Id, cancellationToken);

			if (discount == null)
			{
				logger.LogWarning(
				"Discount deletion aborted. Discount with Id '{DiscountId}' was not found.",
				request.Id);

				return DiscountErrors.NotFound;
			}
			context.Discounts.Remove(discount!);
			await context.SaveChangesAsync(cancellationToken);
			await cache.RemoveByTagAsync("discount", cancellationToken);
			logger.LogInformation("Discount deleted successfully. Id: {DiscountId}", request.Id);
			return Result.Deleted;
		}
	}
}
