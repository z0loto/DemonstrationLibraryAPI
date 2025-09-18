using AutoMapper;
using LibraryAPI.Dtos;
using LibraryAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace LibraryAPI.Services
{
    public class BookService
    {
        private readonly ApplicationDbContext _content;
        private readonly ILogger<BookService> _logger;
        private readonly IMemoryCache _memory;
        private readonly IMapper _mapper;

        public BookService(ILogger<BookService> logger, IMemoryCache cache, ApplicationDbContext content, IMemoryCache memory, IMapper mapper)
        {
            _logger = logger;
            _content = content;
            _memory = memory;
            _mapper = mapper;
        } 
        //Объеденить с сортровкой?
        public async Task <List<Answer.Book>> GetAll(SortDto sortSettings)
        {
            List<Answer.Book> books = null;
            if (sortSettings.Genre != string.Empty || sortSettings.Author != string.Empty)
            {
                books = await _content.Book.
                    Where(x => EF.Functions.ILike(x.Author, $"%{sortSettings.Author}%") 
                               && EF.Functions.ILike(x.Genre, $"%{sortSettings.Genre}%"))
                    .Select(b => _mapper.Map<Answer.Book>(b)).ToListAsync();
            }
            
            books = books == null ? await _content.Book .Where(b => b.Pages > sortSettings.Pages)
                .Select(b => _mapper.Map<Answer.Book>(b))
                .ToListAsync() : books.Where(b => b.Pages > sortSettings.Pages).ToList() ;
                //добавить вариативность сортировки по атрибутам
            var sortedBooks = books.Where(b=>b.Pages>sortSettings.Pages)
                .Select(b => _mapper.Map<Answer.Book>(b)).ToList();
            return sortedBooks;
        }

        public async Task <List<Answer.Book>> FindBook(string find)
        {
            var result = await _content.Book
                .Where((b => EF.Functions.ILike(b.Name, $"%{find}%")))
                .Select(b=>_mapper.Map<Answer.Book>(b)).ToListAsync();
            return result;
        }
        /// <summary>
        /// Добавление книги
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool PutBook(Book model)
        {
            //Спртяан код который всегда равен false как сказано в  предупреждении
            // if (model == null)
            // {
            //     return false;
            // }
            _content.Add(model);
            return true;
        }
        /// <summary>
        /// Удаление книги
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task <bool> DeleteBook(string name)
        {
            var delete = await _content.Book.FirstOrDefaultAsync(x => x.Name == name);
            if (delete == null)
            {
                //_logger.LogError("Такой книги нет в базе");
                return false;
            }
            //logger.LogInformation($"Книга {name} успешно удалена");
            //_content.Remove(delete);
            _content.Book.Remove(delete);
            await _content.SaveChangesAsync();
            return true;
        }
        /// <summary>
        /// Сортровка по убыванию по страницам(вывод 3 самых больших книг)
        /// </summary>
        /// <returns></returns>
        public async Task <List<Book>> SortDesceding()
        {
            var result=await _content.Book.OrderByDescending(x => x.Pages).Take(3).ToListAsync();
            return result;

        }

    }
}
