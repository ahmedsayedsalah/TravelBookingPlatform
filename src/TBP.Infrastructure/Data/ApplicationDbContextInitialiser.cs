using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TBP.Domain.Entities.Bookings;
using TBP.Domain.Entities.City;
using TBP.Domain.Entities.Discounts;
using TBP.Domain.Entities.Discounts.Enums;
using TBP.Domain.Entities.Hotel;
using TBP.Domain.Entities.Owner;
using TBP.Infrastructure.Identity;

namespace TBP.Infrastructure.Data;

public sealed class ApplicationDbContextInitialiser(
	ILogger<ApplicationDbContextInitialiser> logger,
	AppDbContext context,
	UserManager<AppUser> userManager,
	RoleManager<IdentityRole<Guid>> roleManager)
{
	private readonly ILogger<ApplicationDbContextInitialiser> _logger = logger;
	private readonly AppDbContext _context = context;
	private readonly UserManager<AppUser> _userManager = userManager;
	private readonly RoleManager<IdentityRole<Guid>> _roleManager = roleManager;

	public async Task InitialiseAsync()
	{
		try
		{
			await _context.Database.EnsureCreatedAsync();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "An error occurred while initialising the database.");
			throw;
		}
	}

	public async Task SeedAsync()
	{
		try
		{
			await TrySeedAsync();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "An error occurred while seeding the database.");
			throw;
		}
	}

	public async Task TrySeedAsync()
	{
		// 0. Default Roles & Users (IdentityUser<Guid>)
		var roles = new[] { "Admin", "Customer" };
		foreach (var roleName in roles)
		{
			if (!await _roleManager.RoleExistsAsync(roleName))
			{
				var roleResult = await _roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
				if (!roleResult.Succeeded)
				{
					throw new InvalidOperationException(
						$"Failed to seed role {roleName}: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
				}
			}
		}

		var seedUsers = new[]
		{
			(Id: new Guid("c6c45f7c-2dfe-4c1e-9a9b-8b173c71b32c"), Email: "user1@tbp.local", Role: "Customer"),
			(Id: new Guid("aaf21a7d-8fc3-4c9f-8a8e-1eeec8dcd462"), Email: "user2@tbp.local", Role: "Customer"),
			(Id: new Guid("f44c3eb4-2c8a-4a77-a31b-04c4619aa15a"), Email: "admin@tbp.local", Role: "Admin")
		};

		var resolvedUserIds = new Dictionary<string, Guid>();

		foreach (var u in seedUsers)
		{
			var user = await _userManager.FindByEmailAsync(u.Email);
			if (user is null)
			{
				user = new AppUser
				{
					Id = u.Id,
					UserName = u.Email,
					Email = u.Email,
					EmailConfirmed = true
				};

				var createResult = await _userManager.CreateAsync(user, "P@ssword123!");
				if (!createResult.Succeeded)
				{
					throw new InvalidOperationException(
						$"Failed to seed user {u.Email}: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
				}

				if (!await _userManager.IsInRoleAsync(user, u.Role))
				{
					var roleAssignResult = await _userManager.AddToRoleAsync(user, u.Role);
					if (!roleAssignResult.Succeeded)
					{
						throw new InvalidOperationException(
							$"Failed to assign role {u.Role} to {u.Email}: {string.Join(", ", roleAssignResult.Errors.Select(e => e.Description))}");
					}
				}
			}

			resolvedUserIds[u.Email] = user.Id;
		}

		// 1. Cities
		if (!await _context.Cities.AnyAsync())
		{
			var cities = new[]
			{
				City.Create(
					new Guid("f9e85d04-548c-4f98-afe9-2a8831c62a90"),
					"New York",
					"United States",
					"US",
					"NYC").Value,
				City.Create(
					new Guid("8d2aeb7a-7c67-4911-aa2c-d6a3b4dc7e9e"),
					"London",
					"United Kingdom",
					"UK",
					"LDN").Value,
				City.Create(
					new Guid("3c7e66f5-46a9-4b8d-8e90-85b5a9e2c2fd"),
					"Tokyo",
					"Japan",
					"JP",
					"TKY").Value
			};

			await _context.Cities.AddRangeAsync(cities);
		}

		// 2. Owners
		if (!await _context.Owners.AnyAsync())
		{
			var owners = new[]
			{
				Owner.Create(
					new Guid("a1d1aa11-12e7-4e0f-8425-67c1c1e62c2d"),
					"Obada",
					"Yahya",
					"obadayahya.an@gmail.com",
					"0598231234").Value,
				Owner.Create(
					new Guid("77b2c30b-65d0-4ea7-8a5e-71e7c294f117"),
					"Muathe",
					"Jamil",
					"muathejamil@gmail.com",
					"0598242354").Value
			};

			await _context.Owners.AddRangeAsync(owners);
		}

		// 3. Hotels
		if (!await _context.Hotels.AnyAsync())
		{
			var hotels = new[]
			{
				Hotel.Create(
					new Guid("98c2c9fe-1a1c-4eaa-a7f5-b9d19b246c27"),
					new Guid("f9e85d04-548c-4f98-afe9-2a8831c62a90"),
					new Guid("a1d1aa11-12e7-4e0f-8425-67c1c1e62c2d"),
					"Luxury Inn",
					4.5d,
					"123 Main Street",
					"A luxurious hotel with top-notch amenities.",
					"1234567890",
					10).Value,
				Hotel.Create(
					new Guid("bfa4173d-7893-48b9-a497-5f4c7fb2492b"),
					new Guid("8d2aeb7a-7c67-4911-aa2c-d6a3b4dc7e9e"),
					new Guid("a1d1aa11-12e7-4e0f-8425-67c1c1e62c2d"),
					"Cozy Lodge",
					3.8d,
					"456 Oak Avenue",
					"A cozy lodge nestled in the heart of nature.",
					"2012345678",
					3).Value,
				Hotel.Create(
					new Guid("9461e08b-92d3-45da-b6b3-efc0cfcc4a3a"),
					new Guid("3c7e66f5-46a9-4b8d-8e90-85b5a9e2c2fd"),
					new Guid("77b2c30b-65d0-4ea7-8a5e-71e7c294f117"),
					"Sunset Resort",
					4.2d,
					"789 Beachfront Road",
					"A resort with breathtaking sunset views over the ocean.",
					"312345678",
					5).Value
			};

			await _context.Hotels.AddRangeAsync(hotels);
		}

		// 4. RoomTypes
		if (!await _context.RoomTypes.AnyAsync())
		{
			var roomTypes = new[]
			{
				RoomType.Create(
					new Guid("5a5de3b8-3ed8-4f0a-bda9-cf73225a64a1"),
					new Guid("98c2c9fe-1a1c-4eaa-a7f5-b9d19b246c27"),
					RoomCategory.Single,
					100.0m).Value,
				RoomType.Create(
					new Guid("d67ddbe4-1f1a-4d85-bcc1-ec3a475ecb68"),
					new Guid("bfa4173d-7893-48b9-a497-5f4c7fb2492b"),
					RoomCategory.Double,
					150.0m).Value,
				RoomType.Create(
					new Guid("4b4c0ea5-0b9a-4a20-8ad9-77441fb912d2"),
					new Guid("9461e08b-92d3-45da-b6b3-efc0cfcc4a3a"),
					RoomCategory.Suite,
					200.0m).Value
			};

			await _context.RoomTypes.AddRangeAsync(roomTypes);
		}

		// 5. Rooms
		if (!await _context.Rooms.AnyAsync())
		{
			var rooms = new[]
			{
				Room.Create(
					new Guid("a98b8a9d-4c5a-4a90-a2d2-5f1441b93db6"),
					new Guid("5a5de3b8-3ed8-4f0a-bda9-cf73225a64a1"),
					2,
					1,
					"City View",
					4.5m).Value,
				Room.Create(
					new Guid("4e1cb3d9-bc3b-4997-a3d5-0c56cf17fe7a"),
					new Guid("d67ddbe4-1f1a-4d85-bcc1-ec3a475ecb68"),
					3,
					2,
					"Ocean View",
					4.2m).Value,
				Room.Create(
					new Guid("c6898b7e-ee09-4b36-8b20-22e8c2a63e29"),
					new Guid("4b4c0ea5-0b9a-4a20-8ad9-77441fb912d2"),
					4,
					1,
					"Mountain View",
					4.8m).Value
			};

			await _context.Rooms.AddRangeAsync(rooms);
		}

		// 6. Bookings (مربوطة بـ AppUser.Id من نوع Guid)
		if (!await _context.Bookings.AnyAsync())
		{
			var bookings = new[]
			{
				Booking.Create(
					new Guid("7d3155a2-95f8-4d9b-bc24-662ae053f1c9"),
					new Guid("a98b8a9d-4c5a-4a90-a2d2-5f1441b93db6"),
					resolvedUserIds["user1@tbp.local"],
					DateTimeOffset.Parse("2023-01-10"),
					DateTimeOffset.Parse("2023-01-15"),
					DateTimeOffset.Parse("2023-01-20"),
					100m).Value,
				Booking.Create(
					new Guid("efeb3d13-3dab-46c9-aa9a-9f22dd58e06e"),
					new Guid("4e1cb3d9-bc3b-4997-a3d5-0c56cf17fe7a"),
					resolvedUserIds["user2@tbp.local"],
					DateTimeOffset.Parse("2023-01-28"),
					DateTimeOffset.Parse("2023-02-05"),
					DateTimeOffset.Parse("2023-02-10"),
					150m).Value,
				Booking.Create(
					new Guid("0bf4a177-98b8-4f67-8a56-95669c320890"),
					new Guid("c6898b7e-ee09-4b36-8b20-22e8c2a63e29"),
					resolvedUserIds["admin@tbp.local"],
					DateTimeOffset.Parse("2023-03-05"),
					DateTimeOffset.Parse("2023-03-12"),
					DateTimeOffset.Parse("2023-03-18"),
					200m).Value
			};

			await _context.Bookings.AddRangeAsync(bookings);
		}

		// 7. Discounts 
		if (!await _context.Discounts.AnyAsync())
		{
			var discounts = new[]
			{
				Discount.Create(
					new Guid("4b4c0ea5-0b9a-4a20-8ad9-77441fb912d2"),
					new Guid("5a5de3b8-3ed8-4f0a-bda9-cf73225a64a1"),
					0.15m,
					DateTimeOffset.Parse("2023-01-01"),
					DateTimeOffset.Parse("2023-01-31")).Value,
				Discount.Create(
					new Guid("4b4c0ea5-0b9a-4a20-8ad9-77441fb912d2"),
					new Guid("5a5de3b8-3ed8-4f0a-bda9-cf73225a64a1"),
					0.25m,
					DateTimeOffset.Parse("2023-01-01"),
					DateTimeOffset.Parse("2023-01-31")).Value,Discount.Create(
					new Guid("5a5de3b8-3ed8-4f0a-bda9-cf73225a64a1"),
					new Guid("5a5de3b8-3ed8-4f0a-bda9-cf73225a64a1"),
					0.5m,
					DateTimeOffset.Parse("2023-01-01"),
					DateTimeOffset.Parse("2023-01-31")).Value,
				Discount.Create(
					new Guid("5a5de3b8-3ed8-4f0a-bda9-cf73225a64a1"),
					new Guid("5a5de3b8-3ed8-4f0a-bda9-cf73225a64a1"),
					0.1m,
					DateTimeOffset.Parse("2023-01-01"),
					DateTimeOffset.Parse("2023-01-31")).Value
			};

			await _context.Discounts.AddRangeAsync(discounts);
		}

		await _context.SaveChangesAsync();
	}
}

public static class InitialiserExtensions
{
	public static async Task InitialiseDatabaseAsync(this WebApplication app)
	{
		using var scope = app.Services.CreateScope();

		var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();

		await initialiser.InitialiseAsync();
		await initialiser.SeedAsync();
	}
}