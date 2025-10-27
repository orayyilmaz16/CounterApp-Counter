namespace CounterApp.Application
{
    public interface ICounterService
    {
        Task<Guid> CreateCounterAsync();
        Task<int> GetValueAsync(Guid id);
        Task IncrementAsync(Guid id);
        Task DecrementAsync(Guid id);
        Task ResetAsync(Guid id);
    }
}
