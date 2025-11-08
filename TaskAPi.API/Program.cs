
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using TaskAPi.API.Middlewares;
using TaskAPI.Application.AutoMapper;
using TaskAPI.Application.Interfaces.Repositories;
using TaskAPI.Application.Interfaces.Services;
using TaskAPI.Application.Validators;
using TaskAPI.Infrastructure.DataContext;
using TaskAPI.Infrastructure.Repositories;
using TaskAPI.Infrastructure.Services;

namespace TaskAPi.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngularApp",
                    policy =>
                    {
                        policy.WithOrigins("http://localhost:4200")
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });

            // Add services to the container.
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddAutoMapper(typeof(MappingProfile));

            builder.Services.AddControllers();

            //for the fluent validation configuration
            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddValidatorsFromAssemblyContaining<TaskValidator>();

            builder.Services.AddMemoryCache();


            builder.Services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("fixed", config =>
                {
                    config.PermitLimit = 10; 
                    config.Window = TimeSpan.FromSeconds(10); 
                    config.QueueLimit = 0;
                });

            });

            //Dependency injection signing of services
            builder.Services.AddScoped<ITaskRepository, TaskRepository>();
            builder.Services.AddScoped<ITaskService, TaskService>();
            builder.Services.AddAutoMapper(typeof(MappingProfile));

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("AllowAngularApp");
            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.UseRequestTimeout(TimeSpan.FromSeconds(30)); 


            app.MapControllers();

            app.Run();
        }
    }
}
