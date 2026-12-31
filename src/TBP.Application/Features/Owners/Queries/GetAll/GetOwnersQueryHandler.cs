using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Owners.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Owners.Queries.GetAll
{
	public class GetOwnersQueryHandler(
	IAppDbContext context,
	IMapper mapper
	) : IRequestHandler<GetOwnersQuery, Result<List<OwnerDto>>>
	{
		private readonly IAppDbContext context = context;
		private readonly IMapper mapper = mapper;

		public async Task<Result<List<OwnerDto>>> Handle(GetOwnersQuery request, CancellationToken cancellationToken)
		{
			var owners = await context.Owners.AsNoTracking()
				.ToListAsync();

			return mapper.Map<List<OwnerDto>>(owners);
		}
	}
}
