using Microsoft.EntityFrameworkCore;
using PolicyManagementSystem.Models;

namespace PolicyManagementSystem.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Policy> Policies { get; set; }
    public DbSet<PolicyHolder> PolicyHolders { get; set; }

}
