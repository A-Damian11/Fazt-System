using Microsoft.EntityFrameworkCore;
using FeedbackSystem.Models;

namespace FeedbackSystem.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Feedback> Feedbacks { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
