using AutoMapper;
using BookCatalog.Application.DTOs;
using BookCatalog.Domain.Entities;
using java.awt.print;

namespace BookCatalog.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Domain.Entities.Book, BookDto>().ReverseMap();
        
    }
}
