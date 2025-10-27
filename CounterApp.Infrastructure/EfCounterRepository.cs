using Microsoft.EntityFrameworkCore;
using CounterApp.Domain.Entities;

namespace CounterApp.Infrastructure
{
    public class EfCounterRepository
    {
        private readonly CounterDbContext _context;

        public EfCounterRepository(CounterDbContext context) 
        {
            _context = context;
        }

        public async Task<Counter> GetByIdAsync(Guid id)
            => await _context.Counters.FindAsync(id);

        public async Task<Guid> CreateAsync()
        {
            try
            {
                var counter = new CounterApp.Domain.Counter
                {
                    Id = Guid.NewGuid(),
                    Value = 0
                };

                _context.Counters.Add(counter);
               await _context.SaveChangesAsync();

                return counter.Id;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("DB Update Error: " + ex.Message);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("Inner Exception: " + ex.InnerException.Message);
                }
                throw;
            }

        }


        public async Task UpdateAsync(Domain.Entities.Counter counter)
        {
            _context.Counters.Update(counter);
            await _context.SaveChangesAsync();
        }
    }
}
