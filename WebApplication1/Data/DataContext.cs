using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WebApplication1.Modal;

namespace WebApplication1.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions option) : base(option)
        {

        }

        public DbSet<State> states { get; set; }
        public DbSet<Bank> banks { get; set; }
        public DbSet<Holder> holders { get; set; }
    }
}
