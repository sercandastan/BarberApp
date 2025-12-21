using AutoMapper;
using Barber.Application.Abstractions;
using Barber.Application.Mapper.AutoMapper;
using Barber.Application.Services;
using Barber.Domain.Entities;
using Barber.Domain.Repositories;
using Barber.Infrastructure.Data;
using Barber.Infrastructure.Repositories;
using Barber.Infrastructure.Repositories.Concretes;
using Barber.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Text;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);



// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
        .AllowAnyOrigin()  // Her yerden gelen isteði kabul et
        .AllowAnyMethod()  // GET, POST, PUT her þeye izin ver
        .AllowAnyHeader()); // Tüm baþlýklara izin ver
});

builder.Services.AddDataProtection();
builder.Services.AddSingleton(TimeProvider.System);



builder.Services.AddIdentityCore<AppUser>(x =>

{ x.SignIn.RequireConfirmedEmail = true; })
    .AddRoles<AppRole>()
    .AddEntityFrameworkStores<BarberDbContext>()
    .AddDefaultTokenProviders()
    .AddApiEndpoints();
builder.Services.AddDbContext<BarberDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


//AutoMapper Configuration

// AutoMapper, Application katmanýndaki tüm Profile sýnýflarýný otomatik bulur
builder.Services.AddAutoMapper(typeof(Barber.Application.Mapper.AutoMapper.AppointmentProfile).Assembly);


//Services and Repositories Configuration

builder.Services.AddScoped<IAppointmentService, AppointmentManager>();
builder.Services.AddScoped<IServiceService, ServiceManager>();
builder.Services.AddScoped<IEmployeeService, EmployeeManager>();


builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IServiceRepository, ServiceRepository>();


//Token Service Configuration
builder.Services.AddScoped<ITokenService, TokenService>();

//2.Auth Service Kaydý
builder.Services.AddScoped<IAuthService, AuthManager>();



// 1. JWT Ayarlarýný Okur
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

// 2. Authentication Servisini Ekler
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],

        // Gizli anahtarýmýzla imza kontrolü yapar
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),

        // Token süresi dolduðunda tolerans tanýma (Sýfýr tolerans)
        ClockSkew = TimeSpan.Zero
    };
});
builder.Services.AddSwaggerGen(c =>
{
    // 1. API Bilgisi
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Barber API", Version = "v1" });

    // 2. KÝLÝT TANIMI (Security Definition)
    // Swagger'a diyoruz ki: "Ben 'Bearer' isimli bir güvenlik þemasý kullanýyorum.
    // Bu bir JWT token'dýr ve Header'da taþýnýr."
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Token'ýnýzý þu formatta giriniz: Bearer eyJhbGciOi..."
    });

    // 3. KÝLÝT GEREKSÝNÝMÝ (Security Requirement)
    // Swagger'a diyoruz ki: "Bu kilidi tüm endpoint'lerde varsayýlan olarak göster."
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});



builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();


app.Run();
