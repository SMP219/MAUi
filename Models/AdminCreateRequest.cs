using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PApp.Models
{
    public class AdminCreateRequest
    {
        public string name { set; get; }
        public string password { set; get; }
        public string role { set; get; }
        public string roll { set; get; }
        public string username { set; get; }
    }

    public class AdminCreateRequestStudent
    {
        public string name { get; set; }
        public string password { get; set; }
        public string role { get; set; } = "student"; // fixed, no need to send
        public string username { get; set; }
        public string roll { get; set; } // required for student
    }
}
