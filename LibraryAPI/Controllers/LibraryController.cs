using LibraryAPI.Dtos;
using LibraryAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LibraryController : ControllerBase
    {
        private readonly BookService _service;

        public LibraryController(BookService service)
        {
            _service = service;
        }
        [Authorize]
        [HttpGet]
        public ActionResult GetAll([FromQuery]SortDto sortDto)
        {
            var result = _service.GetAll(sortDto);
            if (result.Count == 0)
            {
                return NotFound();
            }
            return Ok(result);
        }
        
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
        
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult PutBook([FromBody]Answer.Book book)
        {
            if (!ModelState.IsValid && book == null) return BadRequest();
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
    }
}
