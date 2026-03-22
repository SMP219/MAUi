using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PApp.Models
{
    public class OutpassRequest
    {
        public string reason { get; set; }               // e.g. "Medical", "Family", "Personal"
        public string details { get; set; }              // optional description
        public string out_time { get; set; }             // ISO datetime, planned exit
        public string expected_return_time { get; set; } // ISO datetime
        // Optional: attachment later (photo/file)
    }

    public class OutpassResponse
    {
        public int outpass_id { get; set; }
        public string message { get; set; }
        public string status { get; set; }  // pending, approved, rejected
    }
    public class PendingOutpass
    {
        public int id { get; set; }
        public int student_id { get; set; }
        public string roll { get; set; }
        public string student_name { get; set; }
        public string reason { get; set; }
        public string details { get; set; }
        public string out_time { get; set; }
        public string expected_return_time { get; set; }
        public string created_at { get; set; }
    }

    namespace PApp.Models
    {
        public class ApproveRejectRequest
        {
            public string status { get; set; }  // "approved" or "rejected"
            public string reply { get; set; }   // optional comment
        }
    }

}
