using Invigilator_System.DataAccess;
using Invigilator_System.Domain.Interface;
using Invigilator_System.Domain.Model;
using Invigilator_System.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()
    ));
builder.Services.AddDistributedMemoryCache();


builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;

});



// 3. Dependency Injection for Services
builder.Services.AddScoped<IAllocationService, AllocationService>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Check if admin already exists
    if (!db.Users.Any(u => u.Role == "Admin"))
    {
        string hashedPassword = BCrypt.Net.BCrypt.HashPassword("Admin@123");

        db.Users.Add(new User
        {
            FullName = "Default Admin",                   // ✅ Required field
            Email = "admin@example.com",
            PasswordHash = hashedPassword,
            Role = "Admin",
            Position = "System Administrator",            // ✅ ADD this line
            InvigilatorId = null                          // ✅ Only if InvigilatorId is nullable
        });

        db.SaveChanges();
        Console.WriteLine("✅ Default Admin created.");
    }

}


app.UseSession();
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
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
