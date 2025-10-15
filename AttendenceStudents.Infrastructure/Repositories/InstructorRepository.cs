using Attendance.Infrastructure.Interfaces;
using Attendance.Core.Entities;
using Attendance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Attendance.Infrastructure.Repositories
{
    public class InstructorRepository : Repository<Instructor>, IInstructorRepository
    {
        public InstructorRepository(AppDbContext db) : base(db) { }

        public async Task<Instructor?> GetByUsernameAsync(string username)
            => await _set.FirstOrDefaultAsync(i => i.Username == username);
    }
}
