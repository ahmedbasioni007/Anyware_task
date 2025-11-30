using Anyware_Task.Models;
using Anyware_Task.Services.Redius;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace Anyware_Task
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<Anyware_Task.Models.BasioContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("Basio")));


            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddSingleton<IConnectionMultiplexer>(
                 ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis"))
            );

            builder.Services.AddScoped<ICacheService, RedisCacheService>();

            var app = builder.Build();

            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    context.Response.ContentType = "application/json";
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                    var contextFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
                    var env = app.Environment;

                    if (contextFeature != null)
                    {
                        var logger = app.Services.GetRequiredService<ILogger<Program>>();
                        logger.LogError(contextFeature.Error, "Unhandled exception");

                        var response = new ErrorResponse
                        {
                            Message = env.IsDevelopment()
                                ? "Internal Server Error."
                                : "Something went wrong. Please try again later.",

                            Details = env.IsDevelopment()
                                ? contextFeature.Error.Message
                                : null,

                            Path = context.Request.Path
                        };

                        await context.Response.WriteAsJsonAsync(response);
                    }
                });
            });


            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(op => op.SwaggerEndpoint("/swagger/v1/swagger.json", "v1"));
            }

            app.UseAuthorization();

            app.MapControllers();


            app.Run();
        }
    }
}
