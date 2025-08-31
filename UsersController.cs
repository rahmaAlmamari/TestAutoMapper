using AutoMapper;
using Microsoft.AspNetCore.Mvc;
namespace TestAutoMapper
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMapper _mapper;

        public UsersController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetUser()
        {
            var user = new User
            {
                Id = 1,
                FullName = "Rahma Fahad",
                Email = "rahma@example.com"
            };

            // Map User -> UserDto ...
            var userDto = _mapper.Map<UserDto>(user);
            //_mapper is an instance of AutoMapper’s IMapper (injected through dependency injection) ...
            //.Map<UserDto>(user) tells AutoMapper:
            //“Take this User object and create a UserDto object from it using the mapping rules defined in my MappingProfile.” ...


            return Ok(userDto);
        }
    }
}
