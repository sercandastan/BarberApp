using Barber.Domain.Entities;
using Barber.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);



// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDataProtection();
builder.Services.AddSingleton(TimeProvider.System);



builder.Services.AddIdentityCore<AppUser>(x =>

{ x.SignIn.RequireConfirmedEmail = false; })
    .AddRoles<AppRole>()
    .AddEntityFrameworkStores<BarberDbContext>()
    .AddDefaultTokenProviders()
    .AddApiEndpoints();
builder.Services.AddDbContext<BarberDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
