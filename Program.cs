using Microsoft.EntityFrameworkCore;
using ZapatosApp.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<ZapatosContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ZapatosConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

// Ensure DB created and seeded
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ZapatosContext>();
    db.Database.Migrate();
    ZapatoContextSeed.Seed(db);
}

app.Run();
