using SCC_CAFE.Classes;
using SCC_CAFE.Services;
using SCC_CAFE.Pages;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddRazorPages();
builder.Services.AddSingleton<Products>();
builder.Services.AddSingleton<Order>();
builder.Services.AddSingleton<SaleData>();
builder.Services.AddSingleton<SalesModel>();
builder.Services.AddSingleton<SaleDataSelectedValue>();
builder.Services.AddSingleton<OrderProductAvailability>();
builder.Services.AddSingleton<User>();
builder.Services.AddSingleton<AccountCredentialsHolder>();
builder.Services.AddSingleton<AdminEmailHolder>();
builder.Services.AddSingleton<NotificationDisplay>();

builder.Services.AddTransient<EmailService>();

// Add session services
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Set session timeout duration
    options.Cookie.IsEssential = true; // Mark session cookie as essential
});

// Add Authentication services
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Index";
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Add session middleware before routing
app.UseSession();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
