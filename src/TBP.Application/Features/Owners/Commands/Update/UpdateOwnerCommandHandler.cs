using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using TBP.Application.Common.Interfaces;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Owner;

namespace TBP.Application.Features.Owners.Commands.Update
{
	public class UpdateOwnerCommandHandler
	(
	IAppDbContext context,
	ILogger<UpdateOwnerCommandHandler> logger,
	HybridCache cach,
	IMapper mapper
	) : IRequestHandler<UpdateOwnerCommand, Result<Updated>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<UpdateOwnerCommandHandler> logger = logger;
		private readonly HybridCache cach = cach;
		private readonly IMapper mapper = mapper;

		public async Task<Result<Updated>> Handle(UpdateOwnerCommand request, CancellationToken ct)
		{
			var existing = await context.Owners
				.FirstOrDefaultAsync(c => c.Id == request.Id);

			if (existing is null)
			{
				logger.LogWarning("Owner with id: {OwnerId} was not found", request.Id);
				return OwnerErrors.NotFound;
			}

			var result = existing.Update(request.FirstName, request.LastName, request.Email
				, request.PhoneNumber);

			await context.SaveChangesAsync(ct);
			await cach.RemoveByTagAsync("owner", ct);
			logger.LogInformation("Owner updated successfully. Id: {OwnerId}", existing.Id);
			return Result.Updated;
		}
	}
}
