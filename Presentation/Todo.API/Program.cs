
using Microsoft.EntityFrameworkCore;
using Todo.Domain.Interfaces;
using Todo.Persistance;
using Todo.Persistance.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<TodoDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped<ITodoTaskRepository, TodoTaskRepository>();
// Add services to the container.
builder.Services.AddSwaggerDocument(); // NSwag üçün
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();

}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
