
using AttendanceWebAPI.Models;
using AttendanceWebAPI.Repository;
using AttendanceWebAPI.Services;
using Microsoft.EntityFrameworkCore;

namespace AttendanceWebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //Exce
            builder.Services.AddExceptionHandler<GlobalExcepHandle>();
            builder.Services.AddExceptionHandler<NotImplementedExcepHandler>();
            builder.Services.AddExceptionHandler<BadRequestExcepHandler>();
            builder.Services.AddExceptionHandler<NotFoundExcepHandler>();
            // builder.Services.AddProblemDetails();

            //Added by akshay start
            //Register DbContext with DB connection
            var provider = builder.Services.BuildServiceProvider();
            var config = provider.GetService<IConfiguration>();
            builder.Services.AddDbContext<CompanyWorkingStandardContext>(i => i.UseSqlServer(config?.GetConnectionString("dbConnection")));
            builder.Services.AddScoped<IAttendRepository, AttendRepositoy>();
            builder.Services.AddScoped<IAttendService, AttendService>();


            //Added by akshay end 



            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseExceptionHandler( _ => { }); //default

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
