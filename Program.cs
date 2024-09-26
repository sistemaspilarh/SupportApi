using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using SupportApi.Models;
using SupportApi.Services.EmailService;
using SupportApi.Services.ServicesProcess.Users;
using SupportApi.Services.ServicesProcess.Categories;
using SupportApi.Services.ServicesProcess.Functions;
using SupportApi.Services.ServicesProcess.Branches;
using SupportApi.Services.ServicesProcess.Tickets;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using SupportApi.Services.SmsService;
using SupportApi.Services.ProcessQueue;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddDbContext<SupportPilarhContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("cadenaSQL"));
});
builder.Configuration.AddJsonFile("appsettings.json");
var masterKey = builder.Configuration["settings:masterKey"];
var keyBytes = Encoding.UTF8.GetBytes(masterKey);
builder.Services.AddAuthentication(config =>
{
    config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(config =>
{
    config.RequireHttpsMetadata = false;
    config.SaveToken = true;
    config.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IServiceUsers, ServiceUsers>();
builder.Services.AddScoped<IServiceCategory, ServiceCategory>();
builder.Services.AddScoped<IServiceFunctions, ServiceFunctions>();
builder.Services.AddScoped<IServiceBranch, ServiceBranch>();
builder.Services.AddScoped<IServiceTickets, ServiceTickets>();
builder.Services.AddScoped<ISmsService, SmsService>();
builder.Services.AddSingleton<IBackgroundProcess, BackgroundProcess >();
builder.Services.AddHostedService<QueuedHostedService>();
builder.Services.AddControllers().AddJsonOptions(option =>
{
    option.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "Support API", Version = "v1" });
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyHeader()
               .AllowAnyMethod()
               .WithExposedHeaders("Content-Disposition");
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
