using Microsoft.EntityFrameworkCore;
using Prog30kA2.Data;
using Prog30kA2.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite("Data Source=books.db"));
builder.Services.AddScoped<BookService>();

var app = builder.Build();
app.UseStaticFiles();
app.MapControllerRoute("default","{controller=Books}/{action=Index}/{id?}");
using(var scope = app.Services.CreateScope()){var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); db.Database.EnsureCreated();}
app.Run();