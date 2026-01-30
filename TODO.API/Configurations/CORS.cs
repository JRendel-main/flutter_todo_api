using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.HttpOverrides;
using Todo.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Diagnostics;
using Todo.Application.Shared.Response;

namespace Todo.API.Configurations
{
    public class CORS
    {
        internal static void AddCorsPolicy(WebApplicationBuilder builder)
        {
            var corsOptions = new CorsOptions();
            builder.Configuration.GetSection("Cors").Bind(corsOptions);
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("default", policy => policy
                    .WithOrigins(corsOptions.AllowedOrigins?.ToArray() ?? [])
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials());
            });
        }

        internal static void ConfigureCors(WebApplication app)
        {
            app.UseCors("default");
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            });
        }


        internal static void UseExceptionHandler(WebApplication app)
        {
            app.UseExceptionHandler(exceptionHandlerApp =>
            {
                exceptionHandlerApp.Run(async context =>
                {
                    var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
                    var statusCode = exception switch
                    {
                        Todo.Application.Shared.RecordNotFoundException => 404,
                        _ => 500
                    };
                    context.Response.StatusCode = statusCode;
                    context.Response.ContentType = "application/json";
                    var errorResponse = new { message = exception?.Message ?? "An error occurred" };
                    await context.Response.WriteAsJsonAsync(errorResponse);
                });
            });
        }

        internal static void UseSwagger(WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        internal static void ApplyPendingMigrations(WebApplication app)
        {
            try
            {
                using var scope = app.Services.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<TodoDbContext>();

                // Create database if it does not exist
                if (!dbContext.Database.CanConnect())
                {
                    Console.WriteLine("Database not found. Creating...");
                    dbContext.Database.EnsureCreated();
                    Console.WriteLine("Database created successfully.");
                }

                // Apply migrations only (no deletion)
                dbContext.Database.Migrate();
                Console.WriteLine("Database migrations applied successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database migration failed: {ex.Message}");
            }
        }


        public class CorsOptions
        {
            public List<string>? AllowedOrigins { get; set; }
        }
    }
}
