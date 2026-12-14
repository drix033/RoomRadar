using Microsoft.EntityFrameworkCore;
using RoomRadar.Data;
using RoomRadar.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC services.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.AddService<WorkflowSaveFilter>();
});

// SQL Server (SSMS connects to localhost\SQLEXPRESS, database RoomRadar).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<RoomAvailabilityService>();
builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("Mail"));
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<CampusDatabase>();
builder.Services.AddScoped<WorkflowSaveFilter>();

var app = builder.Build();

// Apply migrations and seed the sample room inventory on startup so a fresh clone runs.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    var sqlitePath = Path.Combine(app.Environment.ContentRootPath, "roomradar.db");
    var imported = await SqliteFloorImporter.TryImportAsync(db, sqlitePath);
    if (!imported)
    {
        await SeedData.EnsureSeededAsync(db);
    }

    var accounts = scope.ServiceProvider.GetRequiredService<AccountService>();
    await accounts.EnsureDemoUsersAsync();
    var campus = scope.ServiceProvider.GetRequiredService<CampusDatabase>();
    await campus.LoadWorkflowAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Student}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
