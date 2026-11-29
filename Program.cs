using Library.Domain.Interfaces;
using Library.Infrastructure;
using Library.Infrastructure.Data;
using Library.Infrastructure.Repositories;
using Library.Services;
using Library.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LibraryDbContext>();
builder.Services.AddScoped<IBookRepository, EfBookRepository>();

builder.Services.AddScoped<IBookService, BookService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
