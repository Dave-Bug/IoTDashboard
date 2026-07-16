using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using IoT_Engineering_Dashboard.Data;
using IoT_Engineering_Dashboard.Models;
using IoT_Engineering_Dashboard.Services;
using OfficeOpenXml;

var builder = WebApplication.CreateBuilder(args);
ExcelPackage.License.SetNonCommercialPersonal("Christian");
// Voltage limit notif
builder.Services.AddHostedService<VoltageMailerService>();

// Add services to the container
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages().AddRazorRuntimeCompilation();


builder.Services.AddDbContext<DbContextParameters>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); // Oil Proof DB Connection

builder.Services.AddDbContext<EMSDbContextParameters>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EMSConnection"))); // EMS DB Connection

builder.Services.AddDbContext<PressDbContextParameters>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PressConnection"))); // Press DB Connection

builder.Services.AddDbContext<MoldingDbContextParameters>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MoldingConnection"))); // Press DB Connection

builder.Services.AddDbContext<CircuitDbContextParameters>(Options =>
    Options.UseSqlServer(builder.Configuration.GetConnectionString("CircuitConnection"))); // Circuit DB Connection

builder.Services.AddDbContext<PowerMonitoringDbContextParameters>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PowerMonitoringConnection"))); // Power Monitoring DB Connection

builder.Services.AddDbContext<TemperatureandHumidityMonitoringDbContextParameters>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TemperatureMonitoringConnection"))); // Temperature Monitoring DB Connection

builder.Services.AddDbContext<HarnessDbContextParameters>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("HarnessConnection"))); // Harness DB Connection

builder.Services.AddDbContext<WindingDbContextParameters>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WindingConnection"))); // Winding DB Connection     

builder.Services.AddDbContext<WhatsNewDbContextParameters>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WhatsNewConnection"))); // WhatsNew DB Connection

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=PowerMonitoring}/{action=Index}/{id?}");

app.Run();
