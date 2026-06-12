using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TallerInyectores.BLL;
using TallerInyectores.DAL;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Conexión a la base de datos en Somee
var conn = builder.Configuration.GetConnectionString("TallerDB")!;
builder.Services.AddScoped(_ => new ConexionDB(conn));

// DAL
builder.Services.AddScoped<UsuarioDAL>();
builder.Services.AddScoped<ClienteDAL>();
builder.Services.AddScoped<MecanicoDAL>();
builder.Services.AddScoped<InyectorDAL>();
builder.Services.AddScoped<ServicioDAL>();
builder.Services.AddScoped<OrdenDAL>();
builder.Services.AddScoped<ReciboDAL>();
builder.Services.AddScoped<DashboardDAL>();
builder.Services.AddScoped<ReporteDAL>();

// BLL
builder.Services.AddScoped<UsuarioBLL>();
builder.Services.AddScoped<ClienteBLL>();
builder.Services.AddScoped<MecanicoBLL>();
builder.Services.AddScoped<InyectorBLL>();
builder.Services.AddScoped<ServicioBLL>();
builder.Services.AddScoped<OrdenBLL>();
builder.Services.AddScoped<ReciboBLL>();
builder.Services.AddScoped<DashboardBLL>();

// JWT — Admin (IdRol=1) y Usuario (IdRol=2) pueden autenticarse
var jwtKey = builder.Configuration["Jwt:Key"] ?? "TallerInyectores_SuperSecreto_2025!";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey        = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer          = false,
            ValidateAudience        = false,
            ClockSkew               = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// CORS abierto para la app Android
builder.Services.AddCors(o =>
    o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Urls.Clear();
app.Urls.Add("https://localhost:60920");
app.Urls.Add("http://0.0.0.0:60921");

app.Run();
