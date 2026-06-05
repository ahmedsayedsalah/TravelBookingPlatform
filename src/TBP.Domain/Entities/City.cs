using System;
using TBP.Domain.Common;

namespace TBP.Domain.Entities;

public sealed class City:AuditableEntity
{
    public string CountryName { get; set; }
    public string CountryCode { get; set; }
    public string PostCode { get; set; }
    public readonly List<Hotel> _hotels =[];
    public IEnumerable<Hotel> Hotels => _hotels.AsReadOnly();

    public City()
    {
        
    }

    public City(Guid id,string countryName, string countryCode
    , string postCode,List<Hotel> hotels):base(id)
    {
        CountryName = countryName;
        CountryCode = countryCode;
        PostCode = postCode;
        _hotels = hotels;
    }

}
