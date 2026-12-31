using MediatR;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Owners.Commands.Update
{
	public sealed record UpdateOwnerCommand(
	Guid Id,
	string FirstName,
	string LastName,
	string Email,
	string PhoneNumber
	 ) : IRequest<Result<Updated>>;
}
