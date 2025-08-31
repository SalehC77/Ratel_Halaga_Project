using AutoMapper;
using Ratel_Api.Dto.ManahjPath;
using Ratel_Api.Entities;

namespace Ratel_Api.Helpers.MappingProfile
{
    public class MemorizationPathProfile : Profile
    {
        public MemorizationPathProfile()
        {
            CreateMap<AddMemorizationPathDto, MemorizationPath>();
            CreateMap<UpdateMemorizationPathDto, MemorizationPath>();

            CreateMap<MemorizationPath, GetMemorizationPathDto>();
            CreateMap<MemorizationPath, DetailsMemorizationPathDto>()
                .ForMember(dest => dest.HalaqaIds, opt => opt.MapFrom(src => src.PathHalaqaRelationships.Select(p => p.HalaqaId)));
        }
    }
}
