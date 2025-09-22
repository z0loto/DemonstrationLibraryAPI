using AutoMapper;
using LibraryAPI.Models;

namespace LibraryAPI.Mapper;

public class MappingProfile:Profile
{
    public MappingProfile()
    {
        CreateMap<Book, Answer.Book>();
        CreateMap<Answer.Book, Book>();
    }
}