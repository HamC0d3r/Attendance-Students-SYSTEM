using Attendance.Infrastructure.Interfaces;
using Attendance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Attendance.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _db;
        protected readonly DbSet<T> _set;
        public Repository(AppDbContext db) { _db = db; _set = db.Set<T>(); }

        public virtual async Task AddAsync(T entity) => await _set.AddAsync(entity);
        public virtual void Delete(T entity) => _set.Remove(entity);
        public virtual async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();
        public virtual async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);
        public virtual void Update(T entity) => _set.Update(entity);
        public virtual async Task<int> SaveChangesAsync() => await _db.SaveChangesAsync();
    }
}
