using Microsoft.EntityFrameworkCore;

namespace Anyware_Task.Models
{
    public class BasioContext:DbContext
    {
        public BasioContext(DbContextOptions<BasioContext> options) : base(options)
        {
        }
        public DbSet<Orders> Orders { get; set; }
        


    }
}
