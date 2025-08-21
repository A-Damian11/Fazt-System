using FeedbackSystem.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();   // sirve /wwwroot (incluye /uploads)

app.UseRouting();
// app.UseAuthorization(); // si usas auth, déjalo activo

// ?? default a Feedback/Create
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Feedback}/{action=Create}/{id?}");

app.Run();
