using application.commands.Library.commandhandler;
using domain.repositoryInterfaces;
using Microsoft.EntityFrameworkCore;
using persistence.dbcontext;
using persistence.repositories;
using System.Text.Json.Serialization;

namespace OICWithOnionArch
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            }).ConfigureApiBehaviorOptions(options => { options.SuppressModelStateInvalidFilter = true; });
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("ApplicationDbContext")));
            builder.Services.AddScoped<ILibraryRepo, LibraryRepo>();
            builder.Services.AddScoped<IHostelRepo, HostelRepo>();
            builder.Services.AddScoped<IEducationRepo, EducationRepo>();
            builder.Services.AddScoped<IGuardianRepo, GuardianRepo>();
            builder.Services.AddScoped<IStudentRepo, StudentRepo>();
            builder.Services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(CreateLibraryCommandHandler).Assembly));
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular",
                    builder => builder
                        .WithOrigins("http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials()   // needed if using cookies or auth
                );
            });

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();

            var app = builder.Build();

            app.UseHttpsRedirection();
            app.UseCors("AllowAngular");
            app.UseRouting();


            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
