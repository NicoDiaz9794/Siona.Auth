using Mapster;
using Siona.Auth.Models.DTOs;
using Siona.Auth.Models.Entities;

namespace Siona.Auth.Mappings
{
    public static class MapsterConfiguration
    {
        public static TypeAdapterConfig RegisterMappings()
        {
            var config = new TypeAdapterConfig();

            // UserDto -> User
            config.NewConfig<UserDto, User>()
                .Ignore(dest => dest.UserCreationDate)
                .Ignore(dest => dest.UserModificationDate)
                .Ignore(dest => dest.UserId)
                .Ignore(dest => dest.UserTimestamp)
                .Ignore(dest => dest.Sessions);

            // SessionDto -> UserSession
            config.NewConfig<SessionDto, UserSession>()
                .Ignore(dest => dest.SessionId)
                .Ignore(dest => dest.SessionEnd)
                .Ignore(dest => dest.SessionCreationDate)
                .Ignore(dest => dest.SessionTimestamp)
                .Ignore(dest => dest.User);

            return config;
        }
    }
}
