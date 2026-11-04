using System;
using System.Collections.Generic;
using System.Text;

namespace TourManagementSystem.Application.DTOs.AuthDTO
{
    public class AuthResponseDTO
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}
