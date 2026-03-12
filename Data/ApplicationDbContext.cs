using Crudapp.Models.Entity;
using Microsoft.EntityFrameworkCore;


namespace Crudapp.Data

{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {


        }

        public DbSet<Employee> Employees { get; set; }
    }

    }