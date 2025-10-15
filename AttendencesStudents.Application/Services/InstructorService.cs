using Attendance.Application.Interfaces;
using Attendance.Infrastructure.Interfaces;
using Attendance.Infrastructure.Repositories;
using System.Threading.Tasks;

namespace Attendance.Application.Services
{
    public class InstructorService : IInstructorService
    {
        private readonly IInstructorRepository _repo;
        public InstructorService(IInstructorRepository repo) { _repo = repo; }

        public async Task<bool> ValidateCredentialsAsync(string username, string password)
        {
            var inst = await _repo.GetByUsernameAsync(username);
            
            if (inst == null) 
                return false;
            
            // return BCrypt.Net.BCrypt.Verify(password, inst.PasswordHash);

            return inst.PasswordHash == password;
        }

        public async Task<int?> GetInstructorIdAsync(string username)
        {
            var inst = await _repo.GetByUsernameAsync(username);
            return inst?.InstructorId;
        }
    }
}
