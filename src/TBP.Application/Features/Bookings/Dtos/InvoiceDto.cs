using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBP.Application.Features.Bookings.Dtos
{
	public sealed record InvoiceDto(
	Guid Id ,
	DateTime BookingDate ,
	double Price,
	string HotelName ,
	string OwnerName);
}
