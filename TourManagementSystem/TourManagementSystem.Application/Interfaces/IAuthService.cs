using System;
using System.Collections.Generic;
using System.Text;
using TourManagementSystem.Application.DTOs.AuthDTO;

namespace TourManagementSystem.Application.Interfaces
{
    public interface IAuthService
    {
        public Task <AuthResponseDTO> Register(RegisterDTO registerDTO);

        public Task<AuthResponseDTO> Login(LoginDTO loginDTO);

    }
}
