using System;

namespace ToDayJokesApp.Models 
{
    public class Comment
    {
        public int Id { get; set; }
        public required string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int JokeId { get; set; }
        public virtual Joke? Joke { get; set; }
    }
}