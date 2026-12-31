namespace TBP.Application.Features.Owners.Dtos
{
	public sealed record OwnerDto(
	Guid Id,
	string FirstName,
	string LastName,
	string Email,
	string PhoneNumber
		);
}
