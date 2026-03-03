using LibraryWebAPI.DbContexts;

namespace LibraryWebAPI.Services;

public class MemberBackgroundService : BackgroundService
{
    private readonly AppDbContext _appDbContext;

    public MemberBackgroundService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (true)
        {
            
            Console.WriteLine($"Uzv sayi: {_appDbContext.Members.Count()}");

            
            await Task.Delay(5000);
        }
    }
}