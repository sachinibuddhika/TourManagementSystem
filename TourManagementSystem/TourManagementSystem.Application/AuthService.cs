using System;
using System.Collections.Generic;
using System.Text;
using TourManagementSystem.Application.Common.Interfaces;
using TourManagementSystem.Application.DTOs.AuthDTO;
using TourManagementSystem.Application.DTOs.UserDTO;
using TourManagementSystem.Application.Interfaces;
using TourManagementSystem.Domain;

namespace TourManagementSystem.Application
{
    public class AuthService:IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        private readonly IJWTService _jwtService;

        public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher,IJWTService jWTService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtService = jWTService;
        }

        public  async Task<UserResponseDTO> RegisterUser( RegisterDTO registerDTO)
        {
            var user= await _userRepository.GetUserByUserName(registerDTO.UserName);

            if(user != null)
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
                return new UserResponseDTO
                {
                    Id = newUser.Id,
                    UserName = newUser.UserName
                };
            }
        }

        public async Task<AuthResponseDTO?> LoginUser(LoginDTO loginDTO)
        {
            var user = await _userRepository.GetUserByUserName(loginDTO.UserName);
            if (user == null)
            {
                return null;
            }
            bool isPasswordValid = _passwordHasher.VerifyPassword(user, loginDTO.Password);
            if (!isPasswordValid)
            {
                return null;
            }
            return new AuthResponseDTO
            {
                Id = user.Id,
                UserName = user.UserName,
                Token = _jwtService.GenerateToken(user)
            };
        }

        public Task<AuthResponseDTO> Register(RegisterDTO registerDTO)
        {
            throw new NotImplementedException();
        }

        public Task<AuthResponseDTO> Login(LoginDTO loginDTO)
        {
            throw new NotImplementedException();
        }
    }
}
