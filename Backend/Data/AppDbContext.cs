using Backend.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }
    public DbSet<ServiceOrder> ServiceOrders => Set<ServiceOrder>();
    public DbSet<WorkSession> WorkSessions => Set<WorkSession>();
    public DbSet<Stop> Stops => Set<Stop>();
    public DbSet<StopReason> StopReasons => Set<StopReason>();
    public DbSet<Reprogramming> Reprogrammings => Set<Reprogramming>();
    public DbSet<DistributionList> DistributionLists => Set<DistributionList>();
    public DbSet<DistributionListMember> DistributionListMembers => Set<DistributionListMember>();

    protected override void OnModelCreating(ModelBuilder b)
    {
         base.OnModelCreating(b);

            
            b.Entity<ServiceOrder>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(9).IsUnicode(false);
            });
            
            b.Entity<ServiceOrder>()
                .HasOne(s => s.ActiveSession)
                .WithOne(ws => ws.ServiceOrder)
                .HasForeignKey<WorkSession>(ws => ws.ServiceOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            b.Entity<Stop>()
                .HasOne<WorkSession>()
                .WithMany(ws => ws.Stops)
                .HasForeignKey(s => s.WorkSessionId)
                .OnDelete(DeleteBehavior.Restrict);

            b.Entity<DistributionList>()
                .HasMany(d => d.Members)
                .WithOne()
                .HasForeignKey(m => m.DistributionListId)
                .OnDelete(DeleteBehavior.Cascade);
        }
}
