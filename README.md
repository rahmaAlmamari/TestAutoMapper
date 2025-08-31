# TestAutoMapper

In C#, **AutoMapper** is a popular library used to automatically 
map between **entities (domain models)** and **DTOs (Data Transfer Objects)**.

## 1. Install AutoMapper

Install the AutoMapper.Extensions.Microsoft.DependencyInjection package from NuGet packages:
```CSharp
AutoMapper.Extensions.Microsoft.DependencyInjection
```

## 2. Create Your Models and DTOs

```CSharp
// Domain Model (Entity)
public class User
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
}

// DTO
public class UserDto
{
    public string FullName { get; set; }
    public string Email { get; set; }
}
```

## 3. Create AutoMapper Profile

```CSharp
using AutoMapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Entity -> DTO
        CreateMap<User, UserDto>();

        // DTO -> Entity (if you also need it)
        CreateMap<UserDto, User>();
    }
}
```
~~NOTE:~~
AutoMapper inherits profiles (profiles class in AutoMapper package) to define mapping rules.

## 4. Register AutoMapper in Program.cs

```Csharp
var builder = WebApplication.CreateBuilder(args); //to Create WebAPT templete -empty-

// Add AutoMapper and scan for profiles
builder.Services.AddAutoMapper(typeof(MappingProfile));  

var app = builder.Build();//to Save WebAPI templete 
```

## 5. Inject and Use AutoMapper

In your controller or service, inject IMapper and use it:
```CSharp
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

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

        // Map User -> UserDto
        var userDto = _mapper.Map<UserDto>(user);
       //_mapper is an instance of AutoMapper’s IMapper (injected through dependency injection).
       //.Map<UserDto>(user) tells AutoMapper:
       //“Take this User object and create a UserDto object from it using the mapping rules defined in my MappingProfile.”
       

        return Ok(userDto);
    }
}
```