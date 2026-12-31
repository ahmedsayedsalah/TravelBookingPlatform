using TBP.Domain.Common;
using TBP.Domain.Common.Results;

namespace TBP.Domain.Entities.City;

public static class CityErrors
{
	public static readonly Error NameRequired =
		Error.Validation("City.NameRequired", "City name is required.");

	public static readonly Error CountryNameRequired =
		Error.Validation("City.CountryNameRequired", "Country name is required.");

	public static readonly Error InvalidCountryCode =
		Error.Validation("City.InvalidCountryCode", "Country code must be a valid 2-letter ISO code (e.g., US, UK, JP).");

	public static readonly Error PostCodeRequired =
		Error.Validation("City.PostCodeRequired", "Post code is required.");

	public static readonly Error CityExists =
		Error.Conflict("City.AlreadyExists", "A city with this name already exists in this country.");

	public static readonly Error CannotDeleteCityWithHotels =
		Error.Conflict("City.CannotDelete", "City cannot be deleted because it has existing hotels.");

	public static readonly Error NotFound =
		Error.NotFound("City.NotFound", "City was not found.");
}