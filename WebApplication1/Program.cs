
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Repo.BankRepo;
using WebApplication1.Repo.HoldersRepo;
using WebApplication1.Repo.StateRepo;

namespace WebApplication1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connection = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<DataContext>(option => option.UseSqlServer(connection));


            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();


            builder.Services.AddScoped<IStateRepositry, StateRepositry>();
            builder.Services.AddScoped<IBankRepositry, BankRepositry>();
            builder.Services.AddScoped<IHoldersRepositry, HoldersRepositry>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }


            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
