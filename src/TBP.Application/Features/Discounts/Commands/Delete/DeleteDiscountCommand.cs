using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Discounts.Commands.Delete
{
	public record DeleteDiscountCommand
	(Guid Id):IRequest<Result<Deleted>>;
}
