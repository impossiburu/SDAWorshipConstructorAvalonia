using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SDAWorshipConstructor.DTO
{
    public class JsonPrintDTO
    {
        [JsonPropertyName("$type")]
        public string Type { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string? SelectedSong { get; set; }
        public string? Responsible { get; set; }
    }
}
