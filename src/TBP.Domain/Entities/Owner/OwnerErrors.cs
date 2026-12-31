using TBP.Domain.Common;
using TBP.Domain.Common.Results;

namespace TBP.Domain.Entities.Owner;

public static class OwnerErrors
{
	public static readonly Error FirstNameRequired =
		Error.Validation("Owner.FirstNameRequired", "First name is required.");

	public static readonly Error LastNameRequired =
		Error.Validation("Owner.LastNameRequired", "Last name is required.");

	public static readonly Error EmailRequired =
		Error.Validation("Owner.EmailRequired", "Email is required.");

	public static readonly Error EmailInvalid =
		Error.Validation("Owner.EmailInvalid", "Email format is invalid.");

	public static readonly Error InvalidPhoneNumber =
		Error.Validation("Owner.InvalidPhoneNumber", "Phone number must be 7–15 digits and may start with '+'.");

	public static readonly Error OwnerExists =
		Error.Conflict("Owner.AlreadyExists", "An owner with this email already exists.");

	public static readonly Error CannotDeleteOwnerWithHotels =
		Error.Conflict("Owner.CannotDelete", "Owner cannot be deleted because they have existing hotels.");

	public static readonly Error NotFound =
		Error.NotFound("Owner.NotFound", "Owner was not found.");
}