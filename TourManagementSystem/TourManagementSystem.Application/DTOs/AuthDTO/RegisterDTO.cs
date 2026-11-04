using System;
using System.Collections.Generic;
using System.Text;

namespace TourManagementSystem.Application.DTOs.AuthDTO
{
    public  class RegisterDTO
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
