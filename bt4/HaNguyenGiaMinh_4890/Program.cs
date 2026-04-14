using HaNguyenGiaMinh_4890.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Repo in-memory
builder.Services.AddSingleton<IPhanAnhRepository, InMemoryPhanAnhRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=PhanAnh}/{action=Index}/{id?}");

app.Run();