using CounterApp.Domain;
using CounterApp.Domain.Entities;


namespace CounterApp.Infrastructure
{
    public class InMemoryCounterRepository : ICounterRepository
    {
        private readonly Counter _counter = new();

        public Counter Get() => _counter;
    }
}
