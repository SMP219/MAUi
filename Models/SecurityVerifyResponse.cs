using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PApp.Models
{
    public class SecurityVerifyResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
        public string status { get; set; }  // "out" or "returned"
    }
}
