using ApiRestWorldGaming.Extensions;
using Microsoft.OpenApi.Models;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configuración de JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("La clave JWT (Jwt:Key) no está configurada en appsettings.json");
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ApiRestWorldGaming", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Ingrese el token JWT como: Bearer {token}",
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
            new string[] {}
        }
    });

    // Filtro temporalmente deshabilitado - causa errores con [FromForm] + IFormFile
    // c.OperationFilter<SwaggerFileOperationFilter>();
    
    // Ignorar errores al generar esquemas para evitar que falle Swagger
    c.CustomSchemaIds(type => type.FullName);
    
    // Configuración para manejar mejor los formularios
    c.DescribeAllParametersInCamelCase();
});

builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddControllers();

// Registrar todos los servicios de la aplicación
builder.Services.AddApplicationServices(builder.Configuration);

// Configuración de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWebApp",
        builder =>
        {
            builder.WithOrigins(
                    "http://localhost:5173",
                    "http://localhost:3000",
                    "https://localhost:5173",
                    "https://localhost:3000"
                )
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ApiRestWorldGaming v1");
        c.RoutePrefix = string.Empty; // Esto redirige la raíz a Swagger
    });
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ApiRestWorldGaming v1");
        c.RoutePrefix = "swagger";
    });
}

// Middleware de redirección HTTP a HTTPS
app.UseHttpsRedirection();

// Usar CORS - Debe ir antes de Authentication/Authorization
app.UseCors("AllowWebApp");

// Middleware de extracción de IP del usuario
app.UseMiddleware<ApiRestWorldGaming.Middlewares.IpAddressMiddleware>();

// Middleware de validación de presencia de token JWT
app.UseMiddleware<ApiRestWorldGaming.Security.JwtValidationMiddleware>();

// Middleware de extracción automática de parámetros de paginación
app.UseMiddleware<ApiRestWorldGaming.Security.PaginationMiddleware>();

// Middleware de autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();

// Middleware de manejo de errores JWT
app.UseMiddleware<ApiRestWorldGaming.Security.JwtErrorHandlingMiddleware>();

// Middleware global de manejo de excepciones
app.UseMiddleware<ApiRestWorldGaming.Middlewares.ExceptionMiddleware>();

app.MapControllers();

app.Use(async (context, next) =>
{
    await next(); // Run the next middleware first

    if (context.Response.StatusCode >= 400)
    {
        Console.WriteLine($"Security Event: {context.Request.Path} - Status Code: {context.Response.StatusCode}");
    }
});

app.Run();
