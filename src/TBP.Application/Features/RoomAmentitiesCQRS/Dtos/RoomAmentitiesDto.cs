using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBP.Application.Features.RoomAmentitiesCQRS.Dtos
{
	public record RoomAmentitiesDto
	(
		Guid Id,
		string Name,
	 string Description);
		}
