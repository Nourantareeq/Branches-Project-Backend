using Microsoft.EntityFrameworkCore;
using BranchesAPI.Models;

namespace BranchesAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Branch> Branches { get; set; }
    }
}
