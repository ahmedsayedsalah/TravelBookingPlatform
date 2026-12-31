using TBP.API;
using TBP.Application;
using TBP.Infrastructure;
using TBP.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services
	.AddApplication()
	.AddInfrastructure(builder.Configuration)
	.AddPresentation();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
	await app.InitialiseDatabaseAsync();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
