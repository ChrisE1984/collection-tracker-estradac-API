using collection_tracker_estradac.Dto;

namespace collection_tracker_estradac.Services
{
    public interface IComicsServices
    {
        Task<List<ComicResponseDto>> GetAllAsync();
        Task<ComicResponseDto?> GetByIdAsync(int id);
        Task<ComicResponseDto> CreateAsync (CreateComicDto dto);
        Task<ComicResponseDto?> UpdateAsync (int id, UpdateComicDto dto);
        Task<bool> DeleteAsync (int id);
    }
}