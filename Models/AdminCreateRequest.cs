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
}
