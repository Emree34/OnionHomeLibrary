using AutoMapper;
using OnionHomeLibrary.Application.DTOClasses;
using OnionHomeLibrary.ValidatorStructure.ViewModels.Authors.RequsetModels;
using OnionHomeLibrary.ValidatorStructure.ViewModels.Authors.ResponseModels;
using OnionHomeLibrary.ValidatorStructure.ViewModels.Categories.RequsetModels;
using OnionHomeLibrary.ValidatorStructure.ViewModels.Categories.ResponseModels;
using OnionHomeLibrary.ValidatorStructure.ViewModels.Rooms.RequsetModels;
using OnionHomeLibrary.ValidatorStructure.ViewModels.Rooms.ResponseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.ValidatorStructure.MappingProfiles
{
    public class VmMappingProfile : Profile
    {
        public VmMappingProfile()
        {
            CreateMap<CreateCategoryRequestModel, CategoryDto>();
            CreateMap<UpdateCategoryRequestModel, CategoryDto>();
            CreateMap<CategoryDto, CategoryResponseModel>();

            CreateMap<CreateAuthorRequsetModel, AuthorDto>();
            CreateMap<UpdateAuthorRequestModel, AuthorDto>();
            CreateMap<AuthorDto, AuthorResponseModel>();

            CreateMap<CreateRoomRequsetModel, RoomDto>();
            CreateMap<UpdateRoomRequestModel, RoomDto>();
            CreateMap<RoomDto, RoomResponseModel>();
        }
    }
}
