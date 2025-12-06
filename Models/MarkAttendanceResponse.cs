using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PApp.Models
{
    public class MarkAttendanceResponse
    {
        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("marked_at")]
        public string? Marked_At { get; set; }       
    }
}
