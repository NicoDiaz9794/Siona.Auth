using AutoMapper;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Models.Entities;

namespace Siona.Auth.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User <-> UserDto
            CreateMap<UserDto, User>()
                .ForMember(dest => dest.UserCreationDate, opt => opt.Ignore())
                .ForMember(dest => dest.UserModificationDate, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.UserTimestamp, opt => opt.Ignore())
                .ForMember(dest => dest.Sessions, opt => opt.Ignore());

            // SessionDto -> UserSession
            CreateMap<SessionDto, UserSession>()
                .ForMember(dest => dest.SessionId, opt => opt.Ignore())
                .ForMember(dest => dest.SessionEnd, opt => opt.Ignore())
                .ForMember(dest => dest.SessionCreationDate, opt => opt.Ignore())
                .ForMember(dest => dest.SessionTimestamp, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore());
        }
    }
}
