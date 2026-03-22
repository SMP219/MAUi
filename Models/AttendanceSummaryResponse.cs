using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PApp.Models
{
    public class AttendanceSummaryResponse
    {
        public double overall_percentage { get; set; }
        public int total_classes { get; set; }
        public int present_classes { get; set; }
        public List<FacultyAttendance> faculty_breakdown { get; set; } = new();
    }

    public class FacultyAttendance
    {
        public string faculty_name { get; set; }
        public int total_classes { get; set; }
        public int present_classes { get; set; }
        public double percentage { get; set; }
    }
}
