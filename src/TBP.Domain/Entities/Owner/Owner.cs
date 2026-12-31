using System.Net.Mail;
using System.Text.RegularExpressions;
using TBP.Domain.Common;
using TBP.Domain.Common.Results;

namespace TBP.Domain.Entities.Owner
{
	public sealed class Owner : AuditableEntity
	{
		public string FirstName { get; private set; }
		public string LastName { get; private set; }
		public string Email { get; private set; }
		public string PhoneNumber { get; private set; }
		public string FullName => $"{FirstName} {LastName}";
		private readonly List<Hotel.Hotel> _hotels = new();
		public IEnumerable<Hotel.Hotel> Hotels => _hotels.AsReadOnly();

		public Owner() { }
		public Owner(Guid id,
			   string fName,
			   string lName,
			   string email,
			   string phoneNumber) : base(id)
		{
			FirstName = fName;
			LastName = lName;
			Email = email;
			PhoneNumber = phoneNumber;
		}

		public static Result<Owner> Create(Guid id,
			   string fName,
			   string lName,
			   string email,
			   string phoneNumber)
		{
			if (string.IsNullOrWhiteSpace(fName))
			{
				return OwnerErrors.FirstNameRequired;
			}

			if (string.IsNullOrWhiteSpace(lName))
			{
				return OwnerErrors.LastNameRequired;
			}

			if (string.IsNullOrWhiteSpace(email))
			{
				return OwnerErrors.EmailRequired;
			}

			try
			{
				_ = new MailAddress(email.Trim());
			}
			catch
			{
				return OwnerErrors.EmailInvalid;
			}

			if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^\+?\d{7,15}$"))
			{
				return OwnerErrors.InvalidPhoneNumber;
			}

			return new Owner(id,
			   fName,
			   lName,
			   email,
			   phoneNumber);
		}

		public Result<Updated> Update(
			   string fName,
			   string lName,
			   string email,
			   string phoneNumber)
		{
			if (string.IsNullOrWhiteSpace(fName))
			{
				return OwnerErrors.FirstNameRequired;
			}

			if (string.IsNullOrWhiteSpace(lName))
			{
				return OwnerErrors.LastNameRequired;
			}

			if (string.IsNullOrWhiteSpace(email))
			{
				return OwnerErrors.EmailRequired;
			}

			try
			{
				_ = new MailAddress(email);
			}
			catch
			{
				return OwnerErrors.EmailInvalid;
			}

			if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^\+?\d{7,15}$"))
			{
				return OwnerErrors.InvalidPhoneNumber;
			}

			FirstName = fName;
			LastName = lName;
			Email = email;
			PhoneNumber = phoneNumber;
			return Result.Updated;
		}
	}
}
