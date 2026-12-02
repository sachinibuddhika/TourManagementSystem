using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using TourManagementSystem.Application.Common;
using TourManagementSystem.Application.Common.Interfaces;
using TourManagementSystem.Application.DTOs.UserDTO;
using TourManagementSystem.Application.Interfaces;
using TourManagementSystem.Domain;


namespace TourManagementSystem.Application
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;

            _passwordHasher= passwordHasher;
        }

        public Task<List<User>> GetAllUsers()
        {
            return _userRepository.GetAllUsers();
        }

        public Task<User?> GetUserById(int id)
        {
            return _userRepository.GetUserById(id);
        }

        public async Task<User> AddUser(CreateUserDTO createUserDto)
        {
            var user = new User
            {
                UserName= createUserDto.UserName,
                Password = _passwordHasher.HashingPassword(createUserDto.Password)

            };
      

            await _userRepository.AddUser(user);
            return user;
        }

        public async Task<UserResponseDTO?> UpdateUser(int id, CreateUserDTO createUserDTO)
        {
            var existingUser = await _userRepository.GetUserById(id);

            if (existingUser == null)
            {
                return null;
            }
            existingUser.UserName = createUserDTO.UserName;
            existingUser.Password = _passwordHasher.HashingPassword(createUserDTO.Password);

            await _userRepository.UpdateUser(existingUser);

            var updatedUser = new UserResponseDTO {

                Id = existingUser.Id,
                UserName = existingUser.UserName
            };
            return updatedUser;

        }

        public async Task<bool> DeleteUser(int id)
        {
            var user=await _userRepository.GetUserById(id);

            if (user == null) {
                return false;
            }
            await _userRepository.DeleteUserById(user);
            return true;
        }
    }

}
