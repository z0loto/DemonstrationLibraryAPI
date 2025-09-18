using LibraryAPI.Dtos;
using LibraryAPI.Services;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace LibraryAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LibraryController : ControllerBase
    {
        private readonly ILogger<LibraryController> _logger;
        private readonly IMemoryCache _cache;
        private readonly BookService _service;

        public LibraryController(ILogger<LibraryController> logger, IMemoryCache cache,BookService service)
        {
            _logger = logger;
            _cache = cache;
            _service = service;
        }
        //[Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAll([FromQuery]SortDto sortDto)
        {
            var result = await _service.GetAll(sortDto);
            if (result.Count == 0)
            {
                return NotFound();
            }
            return Ok(result);
        }
        
        // [HttpGet("GetSortGenreOrAuthor/{find}")]
        // public async Task <ActionResult> GetSortByGenreOrAuthor(string find)
        // {
        //     var result =await _service.GetSortByGenreOrAuthor(find);
        //     
        //     if (result.Count == 0)
        //     {
        //         return NotFound();
        //     }
        //     return Ok(result);
        // }
        
        [HttpGet("{find}")]
        public async Task <ActionResult> FindBook([FromRoute] string find)
        {
            var result= await _service.FindBook(find);
            
            if (result.Count == 0)
            {
                return NotFound();
            }
            return Ok(result);
        }
        
        // [HttpGet("SortDecrease")]
        // public async Task <ActionResult> SortDecrease()
        // {
        //     var result = await _service.SortDecrease();
        //     if (!result.Any())
        //     {
        //         return BadRequest();
        //     }
        //     return Ok(result);
        // }
        
        [Authorize(Roles = "Admin")]
        [HttpPost()]
        public IActionResult PutBook([FromBody]Book book)
        {
            var success = _service.PutBook(book);
            if (success) return Ok();
            return BadRequest();
        }
        
        [Authorize(Roles = "Admin")]
        [HttpDelete("{name}")]
        public  async Task<IActionResult> DeleteBook(string name) {
        var success = await _service.DeleteBook(name);
            if (!success)
            {
                return BadRequest();
            }
            return Ok();
        }

        
        // [HttpGet("GenrePlusPages")]
        // public async Task <ActionResult> AutoRplusPages([FromQuery] string genre, [FromQuery] int pages)
        // {
        //     var result=await _service.GenreplusPages(genre, pages);
        //     if (!result.Any())
        //     {
        //         return NotFound();
        //     }
        //     return Ok(result);
        // }
        
        // [HttpGet("AuthorPlusPages")]
        // public async Task <ActionResult> AutoRplusPages([FromQuery] int pages)
        //
        // {
        //     var result = await _service.AutorsPages(pages);
        //     if (!result.Any())
        //     {
        //         return NotFound();
        //     }
        //     return Ok(result);
        // }
        
        [HttpGet("AuthorPlusPages")]
        public async Task <ActionResult> AutorPlusPages()
        {
            var result = await _service.SortDesceding();
            if (!result.Any())
            {
                return NotFound();
            }
            return Ok(result);
        }
    }
}
