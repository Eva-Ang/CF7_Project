using System.Reflection;
using System.Text;
using Geek.Inventory.Data.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configure connection string to the SQLite file.
var parentDir = Directory.GetParent(builder.Environment.ContentRootPath)?.FullName;
var sqliteDbPathComic = Path.Combine(parentDir, "Geek.Inventory.Data", "geekdb.db");
var connectionStringComic = $"Data Source={sqliteDbPathComic}";
builder.Services.AddSingleton<IComicRepository>(sp => new ComicRepository(connectionStringComic));
builder.Services.AddSingleton<ILanguageRepository>(sp => new LanguageRepository(connectionStringComic));
builder.Services.AddSingleton<ISeriesRepository>(sp => new SeriesRepository(connectionStringComic));
builder.Services.AddSingleton<IPublisherRepository>(sp => new PublisherRepository(connectionStringComic));
builder.Services.AddSingleton<IPersonRepository>(sp => new PersonRepository(connectionStringComic));

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Geek Inventory API", Version = "v1" });

    // Add JWT authentication support
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: 'Bearer {token}'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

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
            new string[] { }
        }
    });

    // Include XML comments if generated
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") // your Angular app URL
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

// Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "yourissuer",
            ValidAudience = "youraudience",
            IssuerSigningKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes("V3ryS3cur3L0ngK3yF0rJWTSigningPurp0ses123!"))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "Geek Inventory API v1"); });
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseCors("AllowAngularApp");

app.Run();
