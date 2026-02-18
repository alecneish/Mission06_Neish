using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Mission07_Neish.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<MovieCollectionContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MovieCollectionConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MovieCollectionContext>();

    dbContext.Database.EnsureCreated();

    // Keep legacy sqlite files compatible by adding CopiedToPlex when missing.
    try
    {
        dbContext.Database.ExecuteSqlRaw("ALTER TABLE Movies ADD COLUMN CopiedToPlex INTEGER NULL");
    }
    catch (SqliteException ex) when (ex.Message.Contains("duplicate column name: CopiedToPlex"))
    {
        // Expected when the column already exists.
    }
    catch
    {
        throw;
    }
}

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
    name: "movies",
    pattern: "{controller=Movies}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movies}/{action=Index}/{id?}");

app.Run();
