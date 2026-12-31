using System.Text.RegularExpressions;
using TBP.Domain.Common;
using TBP.Domain.Common.Results;


namespace TBP.Domain.Entities.City;

public sealed class City : AuditableEntity
{
	public string Name { get; private set; }
	public string CountryName { get; private set; }
	public string CountryCode { get; private set; }
	public string PostCode { get; private set; }
	private readonly List<Hotel.Hotel> _hotels = new();
	public IEnumerable<Hotel.Hotel> Hotels => _hotels.AsReadOnly();

	private City()
	{

	}

	private City(Guid id, string name, string countryName, string countryCode
	, string postCode) : base(id)
	{
		Name = name;
		CountryName = countryName;
		CountryCode = countryCode;
		PostCode = postCode;
	}

	public static Result<City> Create(Guid id, string name, string countryName, string countryCode
	, string postCode)
	{
		if (string.IsNullOrWhiteSpace(name))
			return CityErrors.NameRequired;

		if (string.IsNullOrWhiteSpace(countryName))
			return CityErrors.CountryNameRequired;

		if (string.IsNullOrWhiteSpace(countryCode) || !Regex.IsMatch(countryCode, @"^[A-Za-z]{2}")) // EG,JP,US
			return CityErrors.InvalidCountryCode;

		if (string.IsNullOrWhiteSpace(postCode))
			return CityErrors.PostCodeRequired;

		return new City(id, name, countryName, countryCode, postCode);
	}

	public Result<Updated> Update(string name, string countryName, string countryCode
	, string postCode)
	{
		if (string.IsNullOrWhiteSpace(name))
			return CityErrors.NameRequired;

		if (string.IsNullOrWhiteSpace(countryName))
			return CityErrors.CountryNameRequired;

		if (string.IsNullOrWhiteSpace(countryCode) || !Regex.IsMatch(countryCode, @"^[A-Za-z]{2}")) // EG,JP,US
			return CityErrors.InvalidCountryCode;

		if (string.IsNullOrWhiteSpace(postCode))
			return CityErrors.PostCodeRequired;

		Name = name;
		CountryName = countryName;
		CountryCode = countryCode;
		PostCode = postCode;

		return Result.Updated;
	}

}
