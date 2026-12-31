using System.Text.RegularExpressions;
using TBP.Domain.Common;
using TBP.Domain.Common.Results;

namespace TBP.Domain.Entities.Hotel;

public sealed class Hotel : AuditableEntity
{
	public Guid CityId { get; private set; }
	public Guid OwnerId { get; private set; }
	public string Name { get; private set; }
	public double Rating { get; private set; }
	public string StreetAddress { get; private set; }
	public string Description { get; private set; }
	public string PhoneNumber { get; private set; }
	public int FloorsNumber { get; private set; }

	private Hotel()
	{

	}

	private Hotel(Guid id, Guid cityId, Guid ownerId, string name, double rating, string streetAddress
		, string description, string phoneNumber, int floorsNumber) : base(id)
	{
		CityId = cityId;
		OwnerId = ownerId;
		Name = name;
		Rating = rating;
		StreetAddress = streetAddress;
		Description = description;
		PhoneNumber = phoneNumber;
		FloorsNumber = floorsNumber;
	}
	public static Result<Hotel> Create(Guid id, Guid cityId, Guid ownerId, string name, double rating, string streetAddress
		, string description, string phoneNumber, int floorsNumber)
	{
		if (cityId == Guid.Empty)
		{
			return HotelErrors.CityRequired;
		}

		if (ownerId == Guid.Empty)
		{
			return HotelErrors.OwnerRequired;
		}

		if (string.IsNullOrWhiteSpace(name))
		{
			return HotelErrors.NameRequired;
		}

		if (double.IsNaN(rating) || double.IsInfinity(rating) || rating < 0 || rating > 5)
		{
			return HotelErrors.InvalidRating;
		}

		if (string.IsNullOrWhiteSpace(streetAddress))
		{
			return HotelErrors.StreetAddressRequired;
		}

		if (string.IsNullOrWhiteSpace(description))
		{
			return HotelErrors.DescriptionRequired;
		}

		if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^\+?\d{7,15}$"))
		{
			return HotelErrors.InvalidPhoneNumber;
		}

		if (floorsNumber <= 0)
		{
			return HotelErrors.InvalidFloorsNumber;
		}
		return new Hotel(id, cityId, ownerId, name, rating, streetAddress
			, description, phoneNumber, floorsNumber);
	}
	public Result<Updated> Update(Guid cityId, Guid ownerId, string name, double rating, string streetAddress
		, string description, string phoneNumber, int floorsNumber)
	{
		if (cityId == Guid.Empty)
		{
			return HotelErrors.CityRequired;
		}

		if (ownerId == Guid.Empty)
		{
			return HotelErrors.OwnerRequired;
		}

		if (string.IsNullOrWhiteSpace(name))
		{
			return HotelErrors.NameRequired;
		}

		if (double.IsNaN(rating) || double.IsInfinity(rating) || rating < 0 || rating > 5)
		{
			return HotelErrors.InvalidRating;
		}

		if (string.IsNullOrWhiteSpace(streetAddress))
		{
			return HotelErrors.StreetAddressRequired;
		}

		if (string.IsNullOrWhiteSpace(description))
		{
			return HotelErrors.DescriptionRequired;
		}

		if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^\+?\d{7,15}$"))
		{
			return HotelErrors.InvalidPhoneNumber;
		}

		if (floorsNumber <= 0)
		{
			return HotelErrors.InvalidFloorsNumber;
		}
		CityId = cityId;
		OwnerId = ownerId;
		Name = name;
		Rating = rating;
		StreetAddress = streetAddress;
		Description = description;
		PhoneNumber = phoneNumber;
		FloorsNumber = floorsNumber;

		return Result.Updated;
	}
}