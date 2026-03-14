using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PApp.Models
{
    public class StudentFaceResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
        public double confidence { get; set; }   // 0.0 to 1.0
    }
}
