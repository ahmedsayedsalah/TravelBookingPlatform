using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Owners.Dtos;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Owner;

namespace TBP.Application.Features.Owners.Commands.Create
{
	public class CreateOwnerCommandHandler
	(
	IAppDbContext context,
	ILogger<CreateOwnerCommandHandler> logger,
	HybridCache cach,
	IMapper mapper
	) : IRequestHandler<CreateOwnerCommand, Result<OwnerDto>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<CreateOwnerCommandHandler> logger = logger;
		private readonly HybridCache cach = cach;
		private readonly IMapper mapper = mapper;

		public async Task<Result<OwnerDto>> Handle(CreateOwnerCommand request, CancellationToken ct)
		{
			var existedOwner=await context.Owners.FirstOrDefaultAsync(
				o=> o.Email==request.Email.Trim());

			if (existedOwner is not null)
			{
				logger.LogWarning("Duplicate owner email '{Email}'", existedOwner.Email);
				return OwnerErrors.OwnerExists;
			}
			var result = Owner.Create(Guid.NewGuid(),
				request.FirstName, request.LastName, request.Email
				, request.PhoneNumber);

			if (result.IsError)
			{
				return result.Errors;
			}
			context.Owners.Add(result.Value);
			await context.SaveChangesAsync(ct);
			await cach.RemoveByTagAsync("owner", ct);
			logger.LogInformation("Owner created successfully. Id:{Id}", result.Value.Id);
			return mapper.Map<OwnerDto>(result.Value);
		}
	}
}
