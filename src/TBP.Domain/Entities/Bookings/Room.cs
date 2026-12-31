using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using TBP.Domain.Common;
using TBP.Domain.Common.Results;
using TBP.Domain.Entities.Discounts;

namespace TBP.Domain.Entities.Bookings
{
	public sealed class Room : AuditableEntity
	{
		public Guid RoomTypeId { get; private set; }
		public int AdultsCapacity { get; private set; }
		public int ChildernCapacity { get; private set; }
		public string View { get; private set; }
		public decimal Rating { get; private set; }

		private Room()
		{

		}

		public Room(Guid id,Guid roomTypeId, int adultsCapacity,
			int childernCapacity, string view, decimal rating):base(id)
		{
			RoomTypeId = roomTypeId;
			AdultsCapacity = adultsCapacity;
			ChildernCapacity = childernCapacity;
			View = view;
			Rating = rating;
		}

		public static Result<Room> Create(Guid id, Guid roomTypeId, int adultsCapacity,
			int childernCapacity, string view, decimal rating)
		{
			if (roomTypeId == Guid.Empty)
			{
				return RoomErrors.RoomTypeRequired;
			}

			if (adultsCapacity <= 0)
			{
				return RoomErrors.InvalidAdultsCapacity;
			}

			if (childernCapacity < 0)
			{
				return RoomErrors.InvalidChildrenCapacity;
			}

			if (string.IsNullOrWhiteSpace(view))
			{
				return RoomErrors.ViewRequired;
			}

			if (rating < 0 || rating > 5)
			{
				return RoomErrors.InvalidRating;
			}
			return new Room(id,roomTypeId,adultsCapacity
				,childernCapacity,view,rating);
		}

		public Result<Updated> Update(Guid roomTypeId, int adultsCapacity,
			int childernCapacity, string view, decimal rating)
		{
			if (roomTypeId == Guid.Empty)
			{
				return RoomErrors.RoomTypeRequired;
			}

			if (adultsCapacity <= 0)
			{
				return RoomErrors.InvalidAdultsCapacity;
			}

			if (childernCapacity < 0)
			{
				return RoomErrors.InvalidChildrenCapacity;
			}

			if (string.IsNullOrWhiteSpace(view))
			{
				return RoomErrors.ViewRequired;
			}

			if (rating < 0 || rating > 5)
			{
				return RoomErrors.InvalidRating;
			}
			RoomTypeId = roomTypeId;
			AdultsCapacity = adultsCapacity;
			ChildernCapacity = childernCapacity;
			View = view;
			Rating = rating;

			return Result.Updated;
		}
		//public Result<Updated> Patch(string? name, string? description)
		//{
		//	//Name = name ?? Name;
		//	//Description = description ?? Description;
		//	RoomTypeId = roomTypeId ?? RoomTypeId;
		//	AdultsCapacity = adultsCapacity ?? AdultsCapacity;
		//	ChildernCapacity = childernCapacity;
		//	View = view;
		//	Rating = rating;
		//	return Result.Updated;
		//}

	}
}
