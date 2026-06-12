using TallerInyectores.DAL;
using TallerInyectores.BLL;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var conn = builder.Configuration.GetConnectionString("TallerDB")!;
builder.Services.AddScoped(_ => new ConexionDB(conn));
builder.Services.AddScoped<UsuarioDAL>();
builder.Services.AddScoped<ClienteDAL>();
builder.Services.AddScoped<MecanicoDAL>();
builder.Services.AddScoped<InyectorDAL>();
builder.Services.AddScoped<ServicioDAL>();
builder.Services.AddScoped<OrdenDAL>();
builder.Services.AddScoped<ReciboDAL>();
builder.Services.AddScoped<ReporteDAL>();
builder.Services.AddScoped<DashboardDAL>();

builder.Services.AddScoped<UsuarioBLL>();
builder.Services.AddScoped<ClienteBLL>();
builder.Services.AddScoped<MecanicoBLL>();
builder.Services.AddScoped<InyectorBLL>();
builder.Services.AddScoped<ServicioBLL>();
builder.Services.AddScoped<OrdenBLL>();
builder.Services.AddScoped<ReciboBLL>();
builder.Services.AddScoped<ReporteBLL>();
builder.Services.AddScoped<DashboardBLL>();

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.MapControllerRoute(name: "default", pattern: "{controller=Login}/{action=Index}/{id?}");
app.Run();
