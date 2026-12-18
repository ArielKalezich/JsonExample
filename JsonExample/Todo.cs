using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace JsonExample
{
    public class Todo
    {
        public int UserId { get; set; }
        public int Id { get; set; }
        [JsonPropertyName("title")]
        public string? TitleTodo { get; set; }

        public bool Completed { get; set; }

        [JsonIgnore]
        public string Details { get; set; }
    }
}
