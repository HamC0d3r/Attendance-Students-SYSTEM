

namespace Attendance.Application.Interfaces
{
    public interface IInstructorService
    {
        Task<bool> ValidateCredentialsAsync(string username, string password);
        Task<int?> GetInstructorIdAsync(string username);
    }
}
