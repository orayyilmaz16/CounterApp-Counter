using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;



class Program
{
    static async Task Main()
    {
        using IHost host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // DbContext ve Repository servislerini DI container'a ekle
                services.AddDbContext<CounterDbContext>(options =>
                    options.UseSqlServer("Server=ORAY\\SQLEXPRESS;Database=OrayDb;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True"));

                services.AddScoped<ICounterRepository, EfCounterRepository>();
                services.AddScoped<CounterService>();
            })
            .Build();

        // Servisleri al
        using IServiceScope scope = host.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<CounterService>();

        var counterId = await service.CreateCounterAsync();

        while (true)
        {
            Console.Clear();
            var value = await service.GetValueAsync(counterId);
            Console.WriteLine($"Current Value: {value}");
            Console.WriteLine("1 - Increment");
            Console.WriteLine("2 - Decrement");
            Console.WriteLine("3 - Reset");
            Console.WriteLine("0 - Exit");
            Console.Write("Choice: ");

            var input = Console.ReadLine();
            switch (input)
            {
                case "1": await service.IncrementAsync(counterId); break;
                case "2": await service.DecrementAsync(counterId); break;
                case "3": await service.ResetAsync(counterId); break;
                case "0": return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }
}
