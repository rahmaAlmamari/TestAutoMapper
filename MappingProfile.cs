using AutoMapper;
namespace TestAutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Entity -> DTO ...
            CreateMap<User, UserDto>();

            // DTO -> Entity (if you also need it) ...
            CreateMap<UserDto, User>();
        }
    }
}
