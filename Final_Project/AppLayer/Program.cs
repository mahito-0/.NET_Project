using Microsoft.EntityFrameworkCore;
using DAL.EF;
using DAL.Repository;
using DAL.Interfaces;
using BLL.Services;

var builder = WebApplication.CreateBuilder(args);

// Add MVC with Razor runtime compilation
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
builder.Services.AddHttpContextAccessor();

// Session configuration
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Database
builder.Services.AddDbContext<ShobkaajDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DbConn"));
});

// Repos
builder.Services.AddScoped<IUserRepo,UserRepo>();
builder.Services.AddScoped<IJobRepo,JobRepo>();
builder.Services.AddScoped<ICategoryRepo,CategoryRepo>();
builder.Services.AddScoped<IUserTypeRepo,UserTypeRepo>();
builder.Services.AddScoped<IApplicationRepo,ApplicationRepo>();
builder.Services.AddScoped<IPaymentRepo,PaymentRepo>();
builder.Services.AddScoped<IReviewRepo,ReviewRepo>();
builder.Services.AddScoped<INotificationRepo,NotificationRepo>();
builder.Services.AddScoped<IWorkerProfileRepo, WorkerProfileRepo>();

//Services
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<JobService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<UserTypeService>();
builder.Services.AddScoped<AdminService>();
builder.Services.AddScoped<ApplicationService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<ReviewService>();
builder.Services.AddScoped<NotificationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// restore session 
app.Use(async (context, next) =>
{
    var session = context.Session;
    if (string.IsNullOrEmpty(session.GetString("Username")))
    {
        var authCookie = context.Request.Cookies["AuthUser"];
        if (!string.IsNullOrEmpty(authCookie))
        {
            var parts = authCookie.Split('|');
            if (parts.Length == 3 && int.TryParse(parts[0], out int userId))
            {
                session.SetInt32("UserId", userId);
                session.SetString("Username", parts[1]);
                session.SetString("Role", parts[2]);
            }
        }
    }
    await next();
});

app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Home}/{id?}");

app.Run();
