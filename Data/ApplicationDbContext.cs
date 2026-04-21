using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ToDayJokesApp.Models; // تأكد أن حرف D كبير إذا كان اسم مشروعك كذلك

namespace ToDayJokesApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Joke> Jokes { get; set; }
        public DbSet<Comment> Comments { get; set; }
    }
}