using MediatR;
using TBP.Application.Features.Owners.Dtos;
using TBP.Domain.Common.Results;

namespace TBP.Application.Features.Owners.Commands.Create
{
	public sealed record CreateOwnerCommand(
	string FirstName,
	string LastName,
	string Email,
	string PhoneNumber
	 ) : IRequest<Result<OwnerDto>>;
}
