using collection_tracker_estradac.Dto;
using collection_tracker_estradac.Services;
using Microsoft.AspNetCore.Mvc;

namespace collection_tracker_estradac.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComicsController : ControllerBase
    {
        private readonly IComicsServices _services;

        public ComicsController(IComicsServices services)
        {
            _services = services;
        }

        [HttpGet]
        public async Task<ActionResult<List<ComicResponseDto>>> GetAll()
        {
           return Ok(await _services.GetAllAsync());
        }

        [HttpGet("GetByyId/{id}")]
        public async Task<ActionResult<ComicResponseDto>> GetById(int id)
        {
            ComicResponseDto? comic = await _services.GetByIdAsync(id);
            if (comic == null)
            {
                return NotFound();
            }
            return Ok(comic);
        }
        [HttpPost("AddComic")]
        public async Task<ActionResult> Create ([FromBody] CreateComicDto dto)
        {
            ComicResponseDto? comic = await _services.CreateAsync(dto);
            
            return CreatedAtAction(nameof(GetById), new { id = comic.Id }, comic);
        }
        [HttpPut("Update/{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateComicDto dto)
        {
            ComicResponseDto? comic = await _services.UpdateAsync(id, dto);
            if (comic == null)
            {
                return NotFound();
            }
            return Ok(comic);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            bool deleted = await _services.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}