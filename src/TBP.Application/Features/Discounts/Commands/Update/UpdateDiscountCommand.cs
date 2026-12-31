using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Discounts.Commands.Update
{
	public sealed record UpdateDiscountCommand(
	 Guid Id,
	Guid RoomTypeId,
	decimal DiscountPercentage,
	DateTimeOffset FromDate,
	DateTimeOffset EndDate
	 ) : IRequest<Result<Updated>>;
}
