using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBP.Domain.Common;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Discounts;

namespace TBP.Domain.Entities.RoomAmentitiesDom
{
	public sealed class RoomAmentities : AuditableEntity
	{
		public string Name { get; private set; }
		public string Description { get; private set; }
		private readonly List<RoomType> _roomTypes = new();
		public IEnumerable<RoomType> RoomTypes => _roomTypes.AsReadOnly();

		private RoomAmentities()
		{

		}

		private RoomAmentities(Guid id, string name, string description) : base(id)
		{
			Name = name;
			Description = description;
		}

		public static Result<RoomAmentities> Create(Guid id, string name, string description)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				return RoomAmenitiesErrors.NameRequired;
			}

			if (string.IsNullOrWhiteSpace(description))
			{
				return RoomAmenitiesErrors.DescriptionRequired;
			}
			return new RoomAmentities(id, name, description);
		}

		public Result<Updated> Update(string name, string description)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				return RoomAmenitiesErrors.NameRequired;
			}

			if (string.IsNullOrWhiteSpace(description))
			{
				return RoomAmenitiesErrors.DescriptionRequired;
			}
			Description = description;
			Name = name;
			return Result.Updated;
		}
		public Result<Updated> Patch(string? name, string? description)
		{
			if (name is not null && string.IsNullOrWhiteSpace(name))
			{
				return RoomAmenitiesErrors.NameRequired;
			}

			if (description is not null && string.IsNullOrWhiteSpace(description))
			{
				return RoomAmenitiesErrors.DescriptionRequired;
			}
			Name = name ?? Name;
			Description = description ?? Description;
			return Result.Updated;
		}
	}
}
