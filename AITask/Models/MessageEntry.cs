using System;

namespace AITask.Models
{
    public class MessageEntry
    {
        public string Role { get; set; } = string.Empty; // "user" or "assistant"
        public string Content { get; set; } = string.Empty;
    }
}