using BookWebAPI.DbContexts;

namespace BookWebAPI.Services;

public class BookBackgroundService : BackgroundService
{
    private readonly AppDbContext _appDbContext;

    public BookBackgroundService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (true)
        {
           
            Console.WriteLine($"Kitab sayi: {_appDbContext.Books.Count()}");

            
            await Task.Delay(5000);
        }
    }
}