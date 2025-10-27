using CounterApp.Domain.Entities;

namespace CounterApp.Domain
{
    public interface ICounterRepository
    {
        Counter Get();
    }
}
