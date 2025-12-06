using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PApp.Models
{
    public class Logged_User
    {
        public string name { get; set; }
        public string role { get; set; }
        public string token { get; set; }
        public int user_id { get; set; }
    }
}
