var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


//CORS not needed here because only static files
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(3);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".AttendanceWeb.Session";
});

var app = builder.Build();



//app.UseHttpsRedirection();

app.UseRouting();
app.UseSession();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();
app.Run();
