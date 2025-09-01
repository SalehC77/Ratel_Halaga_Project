using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Ratel_Api.Dto.Roles;

namespace Ratel_Api.Helpers.MappingProfile
{
    public class RoleMappingProfile : Profile
    {
        public RoleMappingProfile()
        {
            CreateMap<IdentityRole, GetRoleDto>()
                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Id));
        }
    }
}
