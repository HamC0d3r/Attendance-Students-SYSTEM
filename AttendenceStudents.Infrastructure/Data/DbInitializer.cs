//using Attendance.Core.Entities;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Attendance.Infrastructure.Data
//{
//    public static class DbInitializer
//    {
//        public static async Task InitializeAsync(AppDbContext db)
//        {
//            await db.Database.MigrateAsync();


//            // Seed instructor if none
//            if (!await db.Instructors.AnyAsync())
//            {
//                var admin = new Instructor
//                {
//                    Username = "admin",
//                    // NOTE: store hashed passwords in production. For now: pre-hash with your preferred method.
//                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
//                    FullName = "Instructor Admin"
//                };
//                db.Instructors.Add(admin);
//                await db.SaveChangesAsync();
//            }


//            // Seed 100 students if none exist
//            if (!await db.Students.AnyAsync())
//            {
//                var students = new List<Student>();
//                for (int i = 1; i <= 100; i++)
//                {
//                    students.Add(new Student
//                    {
//                        StudentNumber = $"S{i:D4}",
//                        FullName = $"Student {i}",
//                        Email = $"student{i}@example.com"
//                    });
//                }
//                db.Students.AddRange(students);
//                await db.SaveChangesAsync();
//            }
//        }
//    }
//}
