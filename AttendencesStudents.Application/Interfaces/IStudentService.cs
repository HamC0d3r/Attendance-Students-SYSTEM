using Attendance.Core.Entities;

namespace Attendance.Application.Interfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllAsync();
        Task<Student?> GetByStudentNumberAsync(string studentNumber);
        Task<(int added, int skipped)> ImportFromCsvAsync(Stream csvStream);
    }
}
