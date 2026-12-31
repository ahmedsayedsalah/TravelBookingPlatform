using MediatR;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Common.Interfaces;
using TBP.Application.Features.RoomAmentitiesCQRS.Commands.Delete;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Commands.Delete
{
	public class DeleteRoomAmentitiesCommandHandler
	(
	IAppDbContext context,
	ILogger<DeleteRoomAmentitiesCommand> logger,
	HybridCache cache
	) : IRequestHandler<DeleteRoomAmentitiesCommand, Result<Deleted>>
	{
		private readonly IAppDbContext context = context;
		private readonly ILogger<DeleteRoomAmentitiesCommand> logger = logger;
		private readonly HybridCache cache = cache;

		public async Task<Result<Deleted>> Handle(DeleteRoomAmentitiesCommand request, CancellationToken cancellationToken)
		{
			var roomAmentities = await context.RoomAmentities.FindAsync(request.Id, cancellationToken);

			if (roomAmentities == null)
			{
			}
			context.RoomAmentities.Remove(roomAmentities!);
			await context.SaveChangesAsync(cancellationToken);
			await cache.RemoveByTagAsync("RoomAmentity", cancellationToken);

			return Result.Deleted;
		}
	}
}
