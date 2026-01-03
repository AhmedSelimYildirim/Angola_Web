using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Angola_Web.Models;

namespace Angola_Web.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<Sehir> Sehirler { get; set; }
    public DbSet<TuristikYer> TuristikYerler { get; set; }
    public DbSet<Slider> Sliderlar { get; set; }
}
