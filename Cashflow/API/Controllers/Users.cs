using Cashflow.API.Services;
using Cashflow.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Cashflow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{

    private readonly UsersService _userService;

    public UsersController(UsersService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    public async Task<ActionResult<UserResponseDTO>> CreateUser(UserCreateDTO userDTO)
    {
        var createdUser = await _userService.CreateUser(userDTO);
        return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponseDTO>> GetUserById(int id)
    {
        var user = await _userService.GetUserById(id);
        if (user == null)
        {
            return NotFound();
        }
        return Ok(user);
    }

    [HttpGet]
    public async Task<ActionResult<List<UserResponseDTO>>> GetAllUsers()
    {
        var users = await _userService.GetAllUsers();
        return Ok(users);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UserResponseDTO>> UpdateUser(int id, UserCreateDTO userDTO)
    {
        var updatedUser = await _userService.UpdateUser(id, userDTO);
        return Ok(updatedUser);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUserById(int id)
    {
        await _userService.DeleteUserById(id);
        return NoContent();
    }
}