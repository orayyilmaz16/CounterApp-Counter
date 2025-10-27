
using Counter.
using Microsoft.EntityFrameworkCore;

namespace CounterApp.Infrastructure
{
    public class CounterDbContext : DbContext
    {
        public DbSet<Counter> Counters { get; set; }

        public CounterDbContext(DbContextOptions<CounterDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Counter>().ToTable("Counters"); // tablo adı sabitlenebilir
        }

    }
}
