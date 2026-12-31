using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Features.RoomAmentitiesCQRS.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Commands.Update
{
	public sealed record UpdateRoomAmentitiesCommand(
	Guid Id,
	 string Name,
	 string Description
 ) : IRequest<Result<Updated>>;
}
