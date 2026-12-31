using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Owners.Dtos;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Owner;

namespace TBP.Application.Features.Owners.Queries.GetById
{
	public class GetOwnerByIdQueryHandler
	(
	IAppDbContext context,
	ILogger<GetOwnerByIdQueryHandler> logger,
	IMapper mapper
	) : IRequestHandler<GetOwnerByIdQuery, Result<OwnerDto>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<GetOwnerByIdQueryHandler> logger = logger;
		private readonly IMapper mapper = mapper;

		public async Task<Result<OwnerDto>> Handle(GetOwnerByIdQuery request, CancellationToken cancellationToken)
		{
			var owner = await context.Cities.FirstOrDefaultAsync(c => c.Id == request.Id);

			if (owner is null)
			{
				logger.LogWarning("Owner with id: {Id} was not found", request.Id);
				return OwnerErrors.NotFound;
			}
			return mapper.Map<OwnerDto>(owner);
		}
	}
}
