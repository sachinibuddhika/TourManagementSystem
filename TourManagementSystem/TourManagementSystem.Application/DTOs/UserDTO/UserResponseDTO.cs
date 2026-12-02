using System;
using System.Collections.Generic;
using System.Text;

namespace TourManagementSystem.Application.DTOs.UserDTO
{
    public class UserResponseDTO
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
}
