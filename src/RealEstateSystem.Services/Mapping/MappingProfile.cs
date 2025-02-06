using AutoMapper;

namespace RealEstateSystem.Services.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Property, PropertyViewModel>().ReverseMap();
    }
}