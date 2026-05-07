using AgroExport.Application.Interfaces;
using AgroExport.Application.Services;
using AgroExport.Persistence.Repositories;
using AgroExport.Domain.Interfaces;
using AgroExport.Infrastructure.Repositories;
using AgroExport.Persistence.Context;
using AgroExport.Application.Interfaces.Repositories;
using AgroExport.Application.Interfaces.Services;
using AgroExport.Persistence.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using AgroExport.Domain.Entities;
using AgroExport.WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("MySql"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("MySql"))
    ));

// Configuración de ASP.NET Core Identity
builder.Services.AddIdentity<User, Role>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProveedorRepository, ProveedorRepository>();
builder.Services.AddScoped<IAreaRepository, AreaRepository>();
builder.Services.AddScoped<ITipoSueldoRepository, TipoSueldoRepository>();
builder.Services.AddScoped<ITrabajadorRepository, TrabajadorRepository>();

// Catálogos Sprint 2 Repositorios
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IMaterialAlmacenRepository, MaterialAlmacenRepository>();
builder.Services.AddScoped<IActividadRepository, ActividadRepository>();
builder.Services.AddScoped<IEsquejeRepository, EsquejeRepository>();
builder.Services.AddScoped<IContenedorRepository, ContenedorRepository>();
builder.Services.AddScoped<ITareoRepository, TareoRepository>();
builder.Services.AddScoped<ILoteMicropropagacionRepository, LoteMicropropagacionRepository>();
builder.Services.AddScoped<IMovimientoAlmacenRepository, MovimientoAlmacenRepository>();
builder.Services.AddScoped<IGastoRepository, GastoRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPasswordResetCodeRepository, PasswordResetCodeRepository>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IProveedorService, ProveedorService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IAreaService, AreaService>();
builder.Services.AddScoped<ITipoSueldoService, TipoSueldoService>();
builder.Services.AddScoped<ITrabajadorService, TrabajadorService>();

// Catálogos Sprint 2 Servicios
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IMaterialAlmacenService, MaterialAlmacenService>();
builder.Services.AddScoped<IActividadService, ActividadService>();
builder.Services.AddScoped<IEsquejeService, EsquejeService>();
builder.Services.AddScoped<IContenedorService, ContenedorService>();
builder.Services.AddScoped<ITareoService, TareoService>();
builder.Services.AddScoped<IReporteService, ReporteService>();
builder.Services.AddScoped<ILoteMicropropagacionService, LoteMicropropagacionService>();
builder.Services.AddScoped<IMovimientoAlmacenService, MovimientoAlmacenService>();
builder.Services.AddScoped<IGastoService, GastoService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var jwt = builder.Configuration.GetSection("Jwt");

builder.Services.AddAuthentication(options =>
{
    // Le decimos explícitamente a Identity que use JWT en los endpoints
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
        ValidIssuer = jwt["Issuer"],
        ValidAudience = jwt["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwt["Key"]!)
        ),
        RoleClaimType = ClaimTypes.Role,
        NameClaimType = ClaimTypes.Name
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

// Ejecutar el Seeder de Roles y Admin al arrancar la app
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var userManager = services.GetRequiredService<UserManager<User>>();
        var roleManager = services.GetRequiredService<RoleManager<Role>>();

        // Llama al nuevo seeder con todos los roles y usuarios
        await AgroExport.Persistence.Seed.DatabaseSeeder.SeedRolesAndUsersAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error al ejecutar el Seeder de datos.");
    }
}
// 👆 FIN NUEVO

// 👉 Middleware
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
