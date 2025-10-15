using Attendance.Application.Interfaces;
using Attendance.Application.Services;
using Attendance.Infrastructure.Data;
using Attendance.Infrastructure.Interfaces;
using Attendance.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;

namespace Attendance.API
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);

            // Add Controllers & Swagger
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Database
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Services
            builder.Services.AddScoped<IInstructorService, InstructorService>();
            builder.Services.AddScoped<IStudentService, StudentService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IDeviceService, DeviceService>();
            builder.Services.AddScoped<IAttendanceService, AttendanceService>();

            // Repositories
            builder.Services.AddScoped<IInstructorRepository, InstructorRepository>();
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddScoped<IDeviceRepository, DeviceRepository>();
            builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowWebFrontend", policy =>
                {
                    policy
                        .WithOrigins(
                            "http://localhost:5000",   //  (HTTP)
                            "https://localhost:5001",  //  (HTTPS)
                            "https://localhost:7197",
                            "http://192.168.8.105:7297",  // LAN HTTP
                            "https://192.168.8.105:7197", // LAN HTTPS
                            "http://localhost:5173"    // Vite or React Dev Server
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

            // Session support
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(3);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.Name = ".Attendance.Session";
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //app.UseHttpsRedirection();

            // enable CORS before controllers
            app.UseCors("AllowWebFrontend");

            app.UseStaticFiles();

            app.UseRouting();
            app.UseSession();
            app.MapControllers();
            app.Run();

        }
    }
}
