using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PApp.Models
{
    public class LoginResponse
    {
        public string Name { get; set; }       // "name" in JSON
        public string Role { get; set; }       // "role" in JSON
        public string Token { get; set; }      // "token" in JSON
        public int User_Id { get; set; }       // "user_id" in JSON
    }
}
