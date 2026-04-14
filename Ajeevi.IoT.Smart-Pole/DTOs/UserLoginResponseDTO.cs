using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.DTOs
{
    public class UserLoginResponseDTO
    {
        public string Token { get; set; }
        public long Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string UserName { get; set; }
        public string Role { get; set; }
    }
}
