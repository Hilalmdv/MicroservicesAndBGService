using LibraryWebAPI.DbContexts;
using LibraryWebAPI.Repositories.Abstracts;
using LibraryWebAPI.Repositories.Concretes;
using LibraryWebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<AppDbContext>();
builder.Services.AddScoped<IMemberRepo, MemberRepo>();
builder.Services.AddHostedService<MemberBackgroundService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
