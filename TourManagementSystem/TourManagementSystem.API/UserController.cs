using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System.Net.Sockets;
using TourManagementSystem.Application;
using TourManagementSystem.Application.Common;
using TourManagementSystem.Application.DTOs.UserDTO;
using TourManagementSystem.Domain;

namespace TourManagementSystem.API
{
    [ApiController]
    [Authorize]
    [Route("api/users")]
    public class UserController:ControllerBase
    {

        UserService _userService;
       
        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<ActionResult<User>> AddUser(CreateUserDTO createUserDto)
        {
            var savedUser= await _userService.AddUser(createUserDto);
            return Ok(savedUser);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserResponseDTO>> GetUserById(int id)
        {
           var returnedUser=await _userService.GetUserById(id);
            if (returnedUser == null)
            {
                return NotFound();
            }

            var user=new UserResponseDTO
            {
                Id = returnedUser.Id,
                UserName = returnedUser.UserName
            };
            return Ok(user);

        }

        [HttpGet]
        public async Task<ActionResult<List<UserResponseDTO>>> GetAllUsers()
        {
            var users = await _userService.GetAllUsers();
            if (users == null)
            {
                return NotFound();
            }

            return Ok(users.Select(user => new UserResponseDTO
            {
                Id = user.Id,
                UserName = user.UserName
            }).ToList());

        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<User>> UpdateUserById(int id,CreateUserDTO createdUserDto)
        {
            var updatedUser = await _userService.UpdateUser(id, createdUserDto);
            if (updatedUser == null)
            {
                return NotFound();
            }

            return Ok(updatedUser);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteUserById(int id)
        {
            var deletedUser=await _userService.DeleteUser(id);
            if (!deletedUser)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
