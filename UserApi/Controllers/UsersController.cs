using Microsoft.AspNetCore.Mvc;
using UserApplication.User.Dtos;
using UserApplication.User.interfaces;

namespace UserApi.Controllers;

[Route("api/[controller]")]
[ApiController]

public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserDto userDto)
    {
        var userId = await _userService.CreateUserAsync(userDto);
        return CreatedAtAction(nameof(Create), new { userId });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var user = await _userService.GetUserAsync(id);
        if (user is null) return NotFound();
        return Ok(user);
    }

}
