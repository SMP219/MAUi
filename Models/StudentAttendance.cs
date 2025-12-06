using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PApp.Models
{
    public class StudentAttendance
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("marked_at")]
        public string? MarkedAt { get; set; }   // null or missing if absent

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("present")]
        public bool Present { get; set; }

        [JsonPropertyName("roll")]
        public string Roll { get; set; }
    }
}
