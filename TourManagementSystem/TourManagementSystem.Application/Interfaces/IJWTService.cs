using System;
using System.Collections.Generic;
using System.Text;
using TourManagementSystem.Domain;

namespace TourManagementSystem.Application.Interfaces
{
    public interface IJWTService
    {
        public string GenerateToken(User user);
    }
}
