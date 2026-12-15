using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using collection_tracker_estradac.Models;

namespace collection_tracker_estradac.Repositories
{
    public interface IComicsRepository
    {
        Task<List<Comics>> GetAllAsync();
        Task<Comics?> GetByIdAsync(int id);
        Task<Comics> AddAsync(Comics comic);
        Task UpdateAsync (Comics comic);
        Task DeleteAsync(Comics comic);
    }
}