using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;
using Serilog.Filters;
using Serilog.Sinks.MSSqlServer;
using SupportApi.Models;
using SupportApi.Models.ActivosFijos;
using SupportApi.Services.EmailService;
using SupportApi.Services.ProcessQueue;
using SupportApi.Services.ServicesProcess.ActivosFijos;
using SupportApi.Services.ServicesProcess.Branches;
using SupportApi.Services.ServicesProcess.Categories;
using SupportApi.Services.ServicesProcess.Functions;
using SupportApi.Services.ServicesProcess.Reports;
using SupportApi.Services.ServicesProcess.Tickets;
using SupportApi.Services.ServicesProcess.Users;
using SupportApi.Services.SmsService;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
// Configurar Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .Filter.ByIncludingOnly(e =>
                        (e.Level == LogEventLevel.Information && e.MessageTemplate.Text.Contains("Informativo")) ||
                        e.Level == LogEventLevel.Warning ||
                        e.Level == LogEventLevel.Error ||
                        e.Level == LogEventLevel.Fatal)
    .WriteTo.Console()
    .WriteTo.MSSqlServer(
        connectionString: builder.Configuration.GetConnectionString("cadenaSQL"),
        sinkOptions: new MSSqlServerSinkOptions { SchemaName = "support", TableName = "Logs", AutoCreateSqlTable = true },
        restrictedToMinimumLevel: LogEventLevel.Information,
        columnOptions: GetSqlColumnOptions()) // Configuración de las columnas de la tabla de logs
    .CreateLogger();

// Configurar Serilog como el sistema de logging
builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddDbContext<SupportPilarhContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("cadenaSQL"));
});
builder.Services.AddDbContext<ActivosFijosContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("cadenaSQLFBS"));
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
builder.Services.AddHttpClient();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IServiceUsers, ServiceUsers>();
builder.Services.AddScoped<IServiceCategory, ServiceCategory>();
builder.Services.AddScoped<IServiceFunctions, ServiceFunctions>();
builder.Services.AddScoped<IServiceBranch, ServiceBranch>();
builder.Services.AddScoped<IServiceTickets, ServiceTickets>();
builder.Services.AddScoped<ISmsService, SmsService>();
builder.Services.AddSingleton<IBackgroundProcess, BackgroundProcess>();
builder.Services.AddHostedService<QueuedHostedService>();
builder.Services.AddScoped<IServiceReports, ServiceReports>();
//Activos fijos
builder.Services.AddScoped<IActivosFijos, ActivosFijos>();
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
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowSpecificOrigin", builder =>
//    {
//        builder.WithOrigins("http://pilarhdev:8004") // Dominios específicos
//               .AllowAnyHeader()
//               .AllowAnyMethod()
//               .WithExposedHeaders("Content-Disposition")
//               .AllowCredentials(); // Si necesitas cookies o encabezados de autenticación
//    });
//});
var app = builder.Build();
app.UseCors("AllowAll");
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

try
{
    Log.Information("Starting up the application");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application start-up failed");
}
finally
{
    Log.CloseAndFlush();
}

// Función para configurar las columnas de la tabla de logs
ColumnOptions GetSqlColumnOptions()
{
    var columnOptions = new ColumnOptions();
    columnOptions.Store.Remove(StandardColumn.Properties);
    columnOptions.Store.Add(StandardColumn.LogEvent);
    columnOptions.TimeStamp.ConvertToUtc = false;
    return columnOptions;
}
