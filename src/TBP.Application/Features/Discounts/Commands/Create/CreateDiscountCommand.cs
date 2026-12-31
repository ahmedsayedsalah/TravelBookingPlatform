using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Application.Features.Cities.Dtos;
using TBP.Application.Features.Discounts.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Discounts.Commands.Create
{
	public sealed record CreateDiscountCommand(
	Guid RoomTypeId,
	decimal DiscountPercentage,
	DateTimeOffset FromDate,
	DateTimeOffset EndDate
	 ) : IRequest<Result<DiscountDto>>;
}
