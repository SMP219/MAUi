using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PApp.Models
{
    public class Complaint
    {
        public int id { get; set; }
        public int student_id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string admin_reply { get; set; }
        public string status { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
    }

    public class ComplaintRequest
    {
        public string title { get; set; }
        public string description { get; set; }
    }

    public class ComplaintResponse
    {
        public int id { get; set; }
        public string message { get; set; }
    }
}
