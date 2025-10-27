using CounterApp.Domain;
using CounterApp.Infrasructure;

namespace CounterApp.Application
{
    public class CounterService : ICounterService
    {
        private readonly EfCounterRepository _repository;

        public CounterService(EfCounterRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> CreateCounterAsync()
            => await _repository.CreateAsync();

        public async Task<int> GetValueAsync(Guid id)
        {
            var counter = await _repository.GetByIdAsync(id);
            return counter?.Value ?? throw new KeyNotFoundException();
        }

        public async Task IncrementAsync(Guid id)
        {
            var counter = await _repository.GetByIdAsync(id);
            counter?.Increment();
            await _repository.UpdateAsync(counter);
        }

        public async Task DecrementAsync(Guid id)
        {
            var counter = await _repository.GetByIdAsync(id);
            counter?.Decrement();
            await _repository.UpdateAsync(counter);
        }

        public async Task ResetAsync(Guid id)
        {
            var counter = await _repository.GetByIdAsync(id);
            counter?.Reset();
            await _repository.UpdateAsync(counter);
        }
    }
}
