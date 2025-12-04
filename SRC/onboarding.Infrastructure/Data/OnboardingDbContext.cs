using Microsoft.EntityFrameworkCore;
using Onboarding.Domain.Entities;
using System.Reflection;

namespace Onboarding.Infrastructure.Data
{
    public class OnboardingDbContext : DbContext
    {
        public OnboardingDbContext(DbContextOptions<OnboardingDbContext> options)
            : base(options)
        {
        }

        // Define your DbSets (tables)
        public DbSet<Student> Students { get; set; } = default!;
        public DbSet<AdmissionApplication> Applications { get; set; } = default!;
        public DbSet<Document> Documents { get; set; } = default!;
        // You would add DbSet for Staff, ParentGuardian, Interview, etc. here too

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply all configurations defined in separate classes (Clean Architecture pattern)
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }

        // Custom SaveChanges to handle audit fields (BaseEntity properties)
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedDate = DateTime.UtcNow;
                        // entry.Entity.CreatedBy = GetCurrentUserId(); // In a real system, you fetch the user ID here
                        break;
                    case EntityState.Modified:
                        entry.Entity.LastModifiedDate = DateTime.UtcNow;
                        // entry.Entity.LastModifiedBy = GetCurrentUserId(); 
                        break;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}