using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Features.Discounts.Dtos;
using TBP.Application.Features.RoomAmentitiesCQRS.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Commands.Create
{
	public sealed record CreateRoomAmentitiesCommand(
	 string Name,
	 string Description
 ) : IRequest<Result<RoomAmentitiesDto>>;
}
