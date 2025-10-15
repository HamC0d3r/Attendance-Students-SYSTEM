using Attendance.Core.Entities;

namespace Attendance.Infrastructure.Interfaces
{
    public interface IInstructorRepository : IRepository<Instructor>
    {
        Task<Instructor?> GetByUsernameAsync(string username);
    }
}
