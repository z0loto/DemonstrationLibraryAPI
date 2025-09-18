using System.Text.Json;
using LibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class Importer : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public Importer(ApplicationDbContext context)
    {
        _context = context;
    }
    [HttpPost("Roles")]
    public async Task<IActionResult> ImportRoles(IFormFile? file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest();
        }
        await using var stream = file.OpenReadStream();
        var roles = await JsonSerializer.DeserializeAsync<List<Role>>(stream);

        if (roles == null)
        {
            BadRequest();
        }
        await _context.Roles.AddRangeAsync(roles);
        await _context.SaveChangesAsync();
        return Ok($"Добавлено {roles.Count} элементов");
    }

    [HttpPost("Books")] 
    public async Task<ActionResult> ImportBooks(IFormFile? file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("Файл пуст");
            }
            
            await using var stream = file.OpenReadStream();
            var books = await JsonSerializer.DeserializeAsync<List<Book>>(stream);

            if (books == null)
            {
                return BadRequest();
            }
                
            await _context.Book.AddRangeAsync(books);
            await _context.SaveChangesAsync();
            return Ok($"Добавлено {books.Count} элементов");
        }
        catch (Exception ex)
        {
            return BadRequest();
        }
    }
}