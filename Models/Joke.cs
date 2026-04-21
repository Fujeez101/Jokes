using System.Collections.Generic;

namespace ToDayJokesApp.Models // تأكد من هذا الاسم
{
    public class Joke
    {
        public int Id { get; set; }
        public required string JokeQuestion { get; set; }
        public required string JokeAnswer { get; set; }
        public int Likes { get; set; } = 0;

        // العلاقة مع التعليقات
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}