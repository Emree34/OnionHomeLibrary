using AutoMapper;
using OnionHomeLibrary.Application.DTOClasses;
using OnionHomeLibrary.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Application.MappingProfiles
{
    public class DtoMappingProfile : Profile
    {
        public DtoMappingProfile()
        {
            CreateMap<RoomDto, Room>().ReverseMap();
            CreateMap<ShelfDto, Shelf>().ReverseMap();  
            CreateMap<CategoryDto, Category>().ReverseMap();
            CreateMap<AuthorDto, Author>().ReverseMap();
            CreateMap<TagDto, Tag>().ReverseMap();
            CreateMap<BookTagDto, BookTag>().ReverseMap();
            CreateMap<BookDto, Book>().ReverseMap();
        }
    }
}
