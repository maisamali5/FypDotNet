using FypDotNet.Controllers;
using FypDotNet.Models;
using FypDotNet.Models.Entities;
using FypDotNet.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Pgvector.EntityFrameworkCore;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddHttpClient<FastApiController>(); //face detection api python controller

builder.Services.AddScoped<IEmbeddingService, EmbeddingService>();
builder.Services.AddScoped<UserSessionCreation>();



//builder.Services.AddDbContext<ApplicationDbContext>(
//     option => option.UseSqlServer(builder.Configuration.GetConnectionString("default"))
//     );

//// Add this after builder initialization
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSQLConnection")));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSQLConnection")
    ,o => o.UseVector()
    );
    options.EnableDetailedErrors();
    options.EnableSensitiveDataLogging(); // Only in development
});


//jwt auth start
var JwtSettings = new JwtSettings();
builder.Configuration.GetSection("JwtSettings").Bind(JwtSettings);
builder.Services.AddSingleton(JwtSettings);


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = true;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = JwtSettings.Issuer,
            ValidAudience = JwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSettings.key))
        };
    });
builder.Services.AddAuthorization();//jwt auth
//////////////

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactNative", policy =>
    {
        policy.WithOrigins(
                "http://localhost:8081", // Your React Native origin
                "http://localhost:19006", // Expo dev server
                "exp://192.168.x.x:19000" // Your specific Expo URL
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();
app.MapControllers();

app.UseRouting();


app.UseCors("ReactNative");

app.UseAuthentication(); //jwt auth
app.UseAuthorization();//jwt auth

app.UseStaticFiles(); // added for storing of users

app.UseHttpsRedirection();

app.Run();
