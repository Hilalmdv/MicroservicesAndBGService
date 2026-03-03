using BookWebAPI.DbContexts;
using BookWebAPI.Repositories.Abstracts;
using BookWebAPI.Repositories.Concretes;
using BookWebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<AppDbContext>();
builder.Services.AddScoped<IBookRepo, BookRepo>();
builder.Services.AddHostedService<BookBackgroundService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
