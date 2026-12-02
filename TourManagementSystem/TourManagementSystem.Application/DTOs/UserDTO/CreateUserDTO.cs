using System;
using System.Collections.Generic;
using System.Text;

namespace TourManagementSystem.Application.DTOs.UserDTO
{
    public class CreateUserDTO
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

    }
}
