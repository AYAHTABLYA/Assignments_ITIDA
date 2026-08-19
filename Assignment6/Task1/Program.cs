using Microsoft.Extensions.Options;
using Asp.Versioning;
using Task1.Services;
using Task1.Repositories;
using Task1.Middleware;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddDbContext<Task1.Data.ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IUserServicecs, UserServices>();
builder.Services.AddScoped<IUser, UserRepo>();
builder.Services.AddScoped<ITaskItemRepo, TaskItemRepo>();
builder.Services.AddScoped<ITaskItemService, TaskItemServices>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddApiVersioning(
    Options =>
    {
        Options.DefaultApiVersion = new ApiVersion (1, 0);
        Options.AssumeDefaultVersionWhenUnspecified = true;
        Options.ReportApiVersions = true;
    }
    ).AddApiExplorer(Options=>

     { Options.GroupNameFormat = "'v'VVV";
Options.SubstituteApiVersionInUrl = true;}    );

var app = builder.Build();
app.UseMiddleware<GlobalExceptionMiddleware>();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
