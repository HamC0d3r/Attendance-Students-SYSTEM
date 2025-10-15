using Attendance.Core.Entities;

namespace Attendance.Infrastructure.Interfaces
{
    public interface IStudentRepository : IRepository<Student>
    {
        Task<Student?> GetByStudentNumberAsync(string studentNumber);
        Task<IEnumerable<Student>> FilterAsync(string? studentNumber, string? name, int? maxAbsences);
    }
}
