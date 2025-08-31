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

        // Mock DB for example ...
        private static List<User> _users = new List<User>
    {
        new User { Id = 1, FullName = "Rahma Fahad", Email = "rahma@example.com" }
    };

        [HttpGet]
        public IActionResult GetUser()
        {
            // Map User -> UserDto ...
            var userDto = _mapper.Map<UserDto>(_users);
            //_mapper is an instance of AutoMapper’s IMapper (injected through dependency injection) ...
            //.Map<UserDto>(user) tells AutoMapper:
            //“Take this User object and create a UserDto object from it using the mapping rules defined in my MappingProfile.” ...
            return Ok(userDto);
        }

        [HttpPost]
        public IActionResult CreateUser(UserDto userDto)
        {
            // DTO -> Entity ...
            var user = _mapper.Map<User>(userDto);

            // Set new user id (manual for example) ...
            user.Id = _users.Count + 1;

            _users.Add(user);

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);

            //return Ok();

        }
    }
}
