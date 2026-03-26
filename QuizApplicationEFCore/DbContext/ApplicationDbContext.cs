using Microsoft.EntityFrameworkCore;
using QuizApplicationEFCore.Models;

namespace QuizApplicationEFCore.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Subjects> Subjects { get; set; }
        public DbSet<Tests> Tests { get; set; }
        public DbSet<TestSubjects> TestSubjects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}