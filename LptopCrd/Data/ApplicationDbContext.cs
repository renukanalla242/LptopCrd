using LptopCrd.Models;
using Microsoft.EntityFrameworkCore;

namespace LptopCrd.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base
            (options)
        {

        }
        public DbSet<Product> products { get; set; }
    }
}
