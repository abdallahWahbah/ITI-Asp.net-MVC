using System.Collections.Generic;

namespace AITask.Models
{
    public class ChatMessage
    {
        public string? UserMessage { get; set; }
        public string? Response { get; set; }

        // Conversation history: earliest first
        public List<MessageEntry> History { get; set; } = new();
    }
}