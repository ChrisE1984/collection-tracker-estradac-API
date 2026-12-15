using collection_tracker_estradac.Models;
using collection_tracker_estradac.Repositories;
using collection_tracker_estradac.Dto;

namespace collection_tracker_estradac.Services
{
    public class ComicsServices : IComicsServices
    {

        private readonly IComicsRepository _repository;

        public ComicsServices (IComicsRepository repository){
            _repository = repository;
        }
        public async Task<List<ComicResponseDto>> GetAllAsync()
        {
            List<Comics> comic = await _repository.GetAllAsync();
            return comic.Select(ToDto).ToList();
        }

        public async Task<ComicResponseDto?> GetByIdAsync(int id)
        {
            Comics? comic = await _repository.GetByIdAsync(id);
            if(comic is null)
            {
                return null;
            }
            return ToDto(comic);
        }
        public async Task<ComicResponseDto> CreateAsync(CreateComicDto dto)
        {
            Comics comic = new Comics();
            comic.Character = dto.Character;
            comic.Title = dto.Title;
            comic.Issue = dto.Issue;
            comic.isGraded = dto.isGraded;

            Comics saved = await _repository.AddAsync(comic);
            return ToDto(saved);
        }
        public async Task<ComicResponseDto?> UpdateAsync(int id, UpdateComicDto dto)
        {
            Comics? comic = await _repository.GetByIdAsync(id);
             if(comic is null)
            {
                return null;
            }
            
            comic.Character = dto.Character;
            comic.Title = dto.Title;
            comic.Issue = dto.Issue;
            comic.isGraded = dto.isGraded;

            await _repository.UpdateAsync(comic);
            return ToDto(comic);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Comics? comic = await _repository.GetByIdAsync(id);
            if(comic is null)
            {
                return false;
            }
            await _repository.DeleteAsync(comic);
            return true;

        }



            private static ComicResponseDto ToDto (Comics comic)
        {
            return new ComicResponseDto
            {
                Id=comic.Id,
                Character=comic.Character,
                Title=comic.Title,
                Issue=comic.Issue,
                isGraded=comic.isGraded
            };
        }
    }
}