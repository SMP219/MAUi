using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PApp.Models
{
    public class LoginRequest
    {
        public string Username { get; set; }   // "username" in JSON
        public string Password { get; set; }   // "password" in JSON
    }
}
