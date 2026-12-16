using collection_tracker_estradac.Data;
using collection_tracker_estradac.Models;
using Microsoft.EntityFrameworkCore;

namespace collection_tracker_estradac.Repositories
{
    public class ComicsRepository : IComicsRepository
    {

        private readonly AppDbContext _db;

        //DI: we never write a "new AppDbContext()" ourselves
        //ASP.NET Core sees this constructor, asks for one and passes it for us
        public ComicsRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<List<Comics>> GetAllAsync()
        {
            return await _db.Comics.ToListAsync();
        }

        public async Task<Comics?> GetByIdAsync(int id)
        {
            return await _db.Comics.FindAsync(id);
        }
        public async Task<Comics> AddAsync(Comics comic)
        {
            _db.Comics.Add(comic);
            await _db.SaveChangesAsync();
            return comic;
        }

        public async Task UpdateAsync(Comics comic)
        {
            _db.Comics.Update(comic);
            await _db.SaveChangesAsync();
        }
    
        public async Task DeleteAsync(Comics comic)
        {
            _db.Comics.Remove(comic);
            await _db.SaveChangesAsync();
        }


}
}