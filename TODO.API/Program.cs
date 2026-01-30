using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Todo.Persistence.Context;
using TODO.APPLICATION.Shared.Security;
using static Todo.API.Configurations.CORS;

var builder = WebApplication.CreateBuilder(args);


// Security
AddCorsPolicy(builder);

// Services
builder.Services.AddControllers();
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TodoDatabase")));
// MediatR expects assembly with handlers
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Todo.Application.Shared.Response.Response).Assembly);
});
// AutoMapper for response mapping
builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(Todo.Application.Shared.Response.Response).Assembly));
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddSwaggerGen(c =>
    c.CustomSchemaIds(type => type.FullName)
);

// Authentication
builder.Services.AddScoped<IJwtProvider, JwtProvider>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
ConfigureCors(app);
app.MapControllers();

ApplyPendingMigrations(app);

app.Run();
