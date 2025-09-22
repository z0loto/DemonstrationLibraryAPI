using AutoMapper;
using LibraryAPI.Dtos;
using LibraryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Services
{
    public class BookService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public BookService( ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        } 
        public List<Answer.Book> GetAll(SortDto sortSettings)
        {
            IQueryable<Book> books = null;
            if (sortSettings.Genre != string.Empty || sortSettings.Author != string.Empty)
            {
                books = _context.Book.Where(x => EF.Functions.ILike(x.Author, $"%{sortSettings.Author}%")
                                                 && EF.Functions.ILike(x.Genre, $"%{sortSettings.Genre}%"))
                    .OrderBy(ss => ss.Id);
                //.Select(b => _mapper.Map<Answer.Book>(b));
            }
            
            books = books == null ? _context.Book.Where(b => b.Pages > sortSettings.Pages).OrderBy(ss=>ss.Id)
                //.Select(b => _mapper.Map<Answer.Book>(b))
                 : books.Where(b => b.Pages > sortSettings.Pages);
            var sortedBooks = books.Where(b=>b.Pages>sortSettings.Pages);

            var orderedBooks = sortSettings.SortAttribute switch
            {
                "Page" when !sortSettings.Descending => sortedBooks.OrderBy(sb => sb.Pages),
                "Page" when sortSettings.Descending => sortedBooks.OrderByDescending(sd => sd.Pages),

                _ => sortSettings.Descending ? sortedBooks.OrderByDescending(sb => sb.Id) :
                    sortedBooks.OrderBy(sb => sb.Id)
            };
            var mappedBooks = _mapper.Map<List<Answer.Book>>(orderedBooks);
            return mappedBooks;
        }
        public async Task <List<Answer.Book>> FindBook(string find)
        {
            var result = await _context.Book
                .Where((b => EF.Functions.ILike(b.Name, $"%{find}%")))
                .Select(b=>_mapper.Map<Answer.Book>(b)).ToListAsync();
            return result;
        }
        public bool PutBook(Answer.Book book)
        {
            var mappedBook = _mapper.Map<Book>(book);
            _context.Book.Add(mappedBook);
            _context.SaveChanges();
            return true;
        }
        public async Task <bool> DeleteBook(string name)
        {
            var delete = await _context.Book.FirstOrDefaultAsync(x => x.Name == name);
            if (delete == null)
            {
                return false;
            }
            _context.Book.Remove(delete);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
