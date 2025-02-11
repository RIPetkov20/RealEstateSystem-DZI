using AutoMapper;
using RealEstateSystem.Presentation.Models;
using RealEstateSystem.Services.DTOs;

namespace RealEstateSystem.Presentation.Mapping;

public class DTOToViewModelMappingProfile : Profile
{
    public DTOToViewModelMappingProfile()
    {
        this.CreateMap<PropertyDTO, PropertyViewModel>().ReverseMap();
    }
}