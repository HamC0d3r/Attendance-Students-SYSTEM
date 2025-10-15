using Attendance.Application.Interfaces;
using Attendance.Core.Entities;
using Attendance.Infrastructure.Repositories;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Attendance.Infrastructure.Interfaces;
namespace Attendance.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        public StudentService(IStudentRepository repo) { _repo = repo; }

        public async Task<IEnumerable<Student>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task<Student?> GetByStudentNumberAsync(string studentNumber) => await _repo.GetByStudentNumberAsync(studentNumber);

        public async Task<(int added, int skipped)> ImportFromCsvAsync(Stream csvStream)
        {
            int added = 0, skipped = 0;
            using var reader = new StreamReader(csvStream);
            var header = await reader.ReadLineAsync();
            
            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();
                
                if (string.IsNullOrWhiteSpace(line)) 
                    continue;
                
                var parts = line.Split(',');
                
                if (parts.Length < 2) { skipped++; continue; }
                
                var studentNumber = parts[0].Trim();
                
                var fullName = parts[1].Trim();
                
                var email = parts.Length > 2 ? parts[2].Trim() : null;
                
                var exists = await _repo.GetByStudentNumberAsync(studentNumber);
                
                if (exists != null) { skipped++; 
                    continue; }
                
                await _repo.AddAsync(new Student { StudentNumber = studentNumber, FullName = fullName, Email = email });
                added++;
            }
           
            await _repo.SaveChangesAsync();
            
            return (added, skipped);
        }
    }
}
