using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.Hotels.Dtos;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Hotel;

namespace TBP.Application.Features.Hotels.Queries.GetById
{
	public class GetHotelByIdQueryHandler(
	IAppDbContext context,
	ILogger<GetHotelByIdQueryHandler> logger,
	IMapper mapper
	) : IRequestHandler<GetHotelByIdQuery, Result<HotelDto>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<GetHotelByIdQueryHandler> logger = logger;
		private readonly IMapper mapper = mapper;

		public async Task<Result<HotelDto>> Handle(GetHotelByIdQuery request, CancellationToken cancellationToken)
		{
			var hotel = await context.Hotels.FirstOrDefaultAsync(h => h.Id == request.Id);
			if (hotel is null)
			{
				logger.LogWarning("Hotel with Id '{HotelId}' was not found.", request.Id);

				return HotelErrors.NotFound; 
			}
			return mapper.Map<HotelDto>(hotel);
		}
	}
}
