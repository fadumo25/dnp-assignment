using Microsoft.AspNetCore.Mvc;
using ApiContracts.DTOs;
using RepositoryContracts;
using Entities;
using System;
using System.Linq;

namespace ForumWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] CreateUserDto createUserDto)
        {
            try
            {
                // Check if username already exists
                var existingUser = _userRepository.GetAll().FirstOrDefault(u => u.Username == createUserDto.UserName);
                if (existingUser != null)
                {
                    return BadRequest("Username already exists");
                }

                // Create new user
                var user = new User
                {
                    Username = createUserDto.UserName,  // Fixed: Username (not UserName)
                    Password = createUserDto.Password
                };

                _userRepository.Add(user);

                // Return the created user as DTO
                var userDto = new UserDto
                {
                    Id = user.Id,
                    UserName = user.Username  // Fixed: user.Username maps to UserDto.UserName
                };

                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, userDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult GetAllUsers([FromQuery] string? usernameContains = null)
        {
            try
            {
                var users = _userRepository.GetAll();
                
                // Apply username filter if provided
                if (!string.IsNullOrEmpty(usernameContains))
                {
                    users = users.Where(u => u.Username.Contains(usernameContains, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                var userDtos = users.Select(u => new UserDto
                {
                    Id = u.Id,
                    UserName = u.Username  // Fixed: user.Username maps to UserDto.UserName
                }).ToList();

                return Ok(userDtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            try
            {
                var user = _userRepository.GetById(id);
                if (user == null)
                {
                    return NotFound();
                }

                var userDto = new UserDto
                {
                    Id = user.Id,
                    UserName = user.Username  // Fixed: user.Username maps to UserDto.UserName
                };

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] UserDto updateUserDto)
        {
            try
            {
                var existingUser = _userRepository.GetById(id);
                if (existingUser == null)
                {
                    return NotFound();
                }

                // Check if new username is available (if changed)
                if (existingUser.Username != updateUserDto.UserName)  // Fixed: Username (not UserName)
                {
                    var userWithSameName = _userRepository.GetAll().FirstOrDefault(u => u.Username == updateUserDto.UserName);
                    if (userWithSameName != null)
                    {
                        return BadRequest("Username already exists");
                    }
                }

                // Update user properties
                existingUser.Username = updateUserDto.UserName;  // Fixed: Username (not UserName)

                _userRepository.Update(existingUser);

                return Ok(updateUserDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var user = _userRepository.GetById(id);
                if (user == null)
                {
                    return NotFound();
                }

                _userRepository.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}