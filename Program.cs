using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db")); // Файл базы создастся сам

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(); // ДОБАВЬ ЭТО: генерирует описание

var app = builder.Build();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();   // ДОБАВЬ ЭТО: включает генератор
    app.UseSwaggerUI(); // ДОБАВЬ ЭТО: включает саму страницу по адресу /swagger
}

app.UseHttpsRedirection();

app.Run();

