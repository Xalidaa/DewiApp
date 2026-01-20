using DewiApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DewiApp.DAL.Contexts
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Worker> Workers { get; set; }
    }
}
