using gym.Models;
using Microsoft.EntityFrameworkCore;

namespace gym.Data
{
    public class AppDbContext: DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Gym> Gyms { get; set; }

        }
}
