using System;
using System.Text;
using Core.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using UseCases.DAL;
using UseCases.Accounts;
using WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddRazorPages(); // UI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "BOLA Core API", Version = "v1" });
});
builder.Services.AddSingleton<InMemoryLoggingService>();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// UseCases
builder.Services.AddScoped<CreateAccountUseCase>();
builder.Services.AddScoped<GetAccountUseCase>();

// Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "https://localhost:5001",
            ValidAudience = "https://localhost:5001",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("super-secret-key-that-is-long-enough"))
        };
    });

var app = builder.Build();

// Seeding
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var createAccount = scope.ServiceProvider.GetRequiredService<CreateAccountUseCase>();

    // dbContext.Database.EnsureDeleted(); // Optional: clean start
    dbContext.Database.EnsureCreated();

    if (!await dbContext.Users.AnyAsync())
    {
        // Use CreateAccountUseCase to seed for consistency
        await createAccount.Invoke(new CreateAccountRequest("alice", "password", "Alice Wonderland", "alice@example.com"));
        await createAccount.Invoke(new CreateAccountRequest("bob", "password", "Bob Builder", "bob@example.com"));
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "BOLA Core API v1"));
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // CSS/JS

app.UseMiddleware<JwtLoggingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapRazorPages(); // UI Routes

app.Run();