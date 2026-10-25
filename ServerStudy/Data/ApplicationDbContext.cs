using Microsoft.EntityFrameworkCore;
using ServerStudy.Models;
using System.Collections.Generic;

namespace ServerStudy.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<GameResult> GameResults { get; set; }

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
    }
}