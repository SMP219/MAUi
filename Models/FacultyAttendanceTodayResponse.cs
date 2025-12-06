using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PApp.Models
{
    public class FacultyAttendanceTodayResponse
    {
        [JsonPropertyName("students")]
        public List<StudentAttendance> Students { get; set; }
    }
}
