using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesFullstackTerca.api.Authentication;
using MoviesFullstackTerca.api.DatabaseContext;
using MoviesFullstackTerca.api.Encrypt;
using MoviesFullstackTerca.api.Request.Login;
using MoviesFullstackTerca.api.Request.Users;
using MoviesFullstackTerca.api.Services;

namespace MoviesFullstackTerca.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly UserService _userService = new();

    [HttpPost]
    public IActionResult Create(UserCreateRequest request)
    {
        var userService = new UserService();

        var isCreated = userService.Create(request);

        if (!isCreated)
            return BadRequest("Error to create user!");

        return Ok("User created with success!");
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var userService = new UserService();

        var user = userService.GetById(id);

        if (user is null)
            return NotFound("User not found!");

        return Ok(user);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var userService = new UserService();

        var isDeleted = userService.Delete(id);

        if (!isDeleted)
            return BadRequest("Error to delete user!");

        return Ok("User deleted with success!");
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UserUpdateRequest request)
    {
        var userService = new UserService();

        var isUpdated = userService.Update(id, request);

        if (!isUpdated)
            return BadRequest("Error to update user!");

        return Ok("User updated with success!");
    }

    [HttpGet("get-all")]
    public IActionResult GetAll()
    {
        var userService = new UserService();

        var users = userService.GetAll();

        return Ok(users);
    }

    [HttpPost]
    public IActionResult Login([FromBody] AuthRequest request)
    {
        using var connection = new DataContext();

        var user = connection.Users
            .AsNoTracking()
            .FirstOrDefault(x =>
                x.Username == request.Username &&
                x.Password == PasswordEncryptor.EncryptPassword(request.Password));

        if (user is null)
            return BadRequest("Login failed!");

        var token = JwtAuthManager.GenerateToken(user.Username);

        return Ok($"Login successful! Jwt: {token}");
    }
}