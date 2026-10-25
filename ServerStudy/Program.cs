using Microsoft.EntityFrameworkCore;
using ServerStudy.Data;

namespace ServerStudy
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionstring = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Defaultconnection missing");

            builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionstring));

            builder.Services.AddControllers();

            var app = builder.Build();
            
            app.MapControllers();

            app.Run();
        }
    }
}
