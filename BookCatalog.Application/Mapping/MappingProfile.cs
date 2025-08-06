using AutoMapper;
using BookCatalog.Application.DTOs;
using BookCatalog.Domain.Entities;
using java.awt.print;

namespace BookCatalog.Application.Mapping;

public class MappingProfile : Profile
{
    
    public MappingProfile()
    {
        // CreateBookDto to Book entity (for creating new books)
        CreateMap<CreateBookDto, Domain.Entities.Book>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()); // Ignore Id since it's auto-generated

        // Book entity to BookDto (for returning data)
        CreateMap<Domain.Entities.Book, BookDto>();
    }
}
