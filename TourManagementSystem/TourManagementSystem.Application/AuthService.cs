using System;
using System.Collections.Generic;
using System.Text;
using TourManagementSystem.Application.Common.Interfaces;
using TourManagementSystem.Application.DTOs.AuthDTO;
using TourManagementSystem.Domain;

namespace TourManagementSystem.Application
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public AuthService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }


        public async Task<AuthResponseDTO> Login(LoginDTO loginDTO)
        {
            var user = await _userRepository.GetUserByUserName(loginDTO.UserName);

            if (user == null)
            {
                throw new Exception("User not found");
            }
            if (!_passwordHasher.VerifyPassword(user, user.Password))
            {
                throw new Exception("Invalid password");
            }

            else
            {
                return new AuthResponseDTO
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Token = "token"
                };
            }
          
        }

        public async Task<AuthResponseDTO> Register(RegisterDTO registerDTO)
        {
            var user = await _userRepository.GetUserByUserName(registerDTO.UserName);
            if (user != null)
            {
                throw new Exception("User already exists");
            }
            else
            {
                var newUser = new User
                {

                    UserName = registerDTO.UserName,
                    Password = _passwordHasher.HashingPassword(registerDTO.Password)
                };
                await _userRepository.AddUser(newUser);
            }

            return new AuthResponseDTO
            {
                Id = user.Id,
                UserName = user.UserName,
                Token = "token"
            };
            }
    }
}
