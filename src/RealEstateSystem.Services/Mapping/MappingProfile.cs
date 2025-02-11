using AutoMapper;
using RealEstateSystem.Data;
using RealEstateSystem.Services.DTOs;

namespace RealEstateSystem.Services.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        this.CreateMap<Data.Property, PropertyDTO>().ReverseMap();
    }
}
