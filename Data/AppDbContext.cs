using Microsoft.EntityFrameworkCore;
using CY_Training.Models;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
   

namespace CY_Training.Data

{
    public class AppDbContext : IdentityDbContext<Users>
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {
            }
        public DbSet<Mission> Missions { get; set; }
    }
    }
