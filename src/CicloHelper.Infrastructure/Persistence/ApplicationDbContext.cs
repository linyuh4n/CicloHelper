namespace CicloHelper.Infrastructure.Persistence;

using CicloHelper.Domain;
using CicloHelper.Domain.Authentication;
using CicloHelper.Domain.MenstrualTracking;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;

public sealed class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<EmailVerificationCode> EmailVerificationCodes => Set<EmailVerificationCode>();
    public DbSet<IdempotencyKey> IdempotencyKeys => Set<IdempotencyKey>();
    public DbSet<MenstrualPeriod> MenstrualPeriods => Set<MenstrualPeriod>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, "IsDeleted");
                var falseConstant = Expression.Constant(false);
                var equal = Expression.Equal(property, falseConstant);
                var lambda = Expression.Lambda(equal, parameter);

                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
        }

        ConfigureUser(modelBuilder);
        ConfigureEmailVerificationCode(modelBuilder);
        ConfigureIdempotencyKey(modelBuilder);
    }

    private static void ConfigureUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.NormalizedEmail).IsRequired().HasMaxLength(256);
            entity.HasIndex(e => e.NormalizedEmail).IsUnique().HasDatabaseName("IX_Users_NormalizedEmail");
            entity.Property(e => e.DisplayName).HasMaxLength(100);
            entity.Property(e => e.Role).IsRequired().HasConversion<int>();
            entity.Property(e => e.Provider).IsRequired().HasConversion<int>();
            entity.Property(e => e.IsActive).IsRequired();
        });
    }

    private static void ConfigureEmailVerificationCode(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EmailVerificationCode>(entity =>
        {
            entity.ToTable("EmailVerificationCodes");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.NormalizedEmail).IsRequired().HasMaxLength(256);
            entity.Property(e => e.CodeHash).IsRequired().HasMaxLength(256);
            entity.Property(e => e.ExpiresAtUtc).IsRequired();
            entity.Property(e => e.UsedAtUtc);
            entity.Property(e => e.InvalidatedAtUtc);
            entity.Property(e => e.FailedAttempts).IsRequired();
            entity.Property(e => e.RequestIpHash).HasMaxLength(256);
            entity.Property(e => e.CorrelationId).IsRequired();

            entity.HasIndex(e => new { e.NormalizedEmail, e.ExpiresAtUtc, e.UsedAtUtc, e.InvalidatedAtUtc })
                .HasDatabaseName("IX_EmailVerificationCodes_Email_Expires_Used_Invalidated");
            entity.HasIndex(e => e.CorrelationId).IsUnique().HasDatabaseName("IX_EmailVerificationCodes_CorrelationId");
        });
    }

    private static void ConfigureIdempotencyKey(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<IdempotencyKey>(entity =>
        {
            entity.ToTable("IdempotencyKeys");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(128);
            entity.Property(e => e.OperationType).IsRequired().HasMaxLength(64);
            entity.Property(e => e.NormalizedEmail).IsRequired().HasMaxLength(256);
            entity.Property(e => e.RequestHash).IsRequired().HasMaxLength(256);
            entity.Property(e => e.Status).IsRequired().HasConversion<int>();
            entity.Property(e => e.ResponsePayload).HasMaxLength(4000);
            entity.Property(e => e.ExpiresAt).IsRequired();
            entity.Property(e => e.CompletedAt);

            entity.HasIndex(e => new { e.Key, e.OperationType })
                .IsUnique()
                .HasDatabaseName("IX_IdempotencyKeys_Key_OperationType");
            entity.HasIndex(e => new { e.NormalizedEmail, e.OperationType, e.CreatedAt })
                .HasDatabaseName("IX_IdempotencyKeys_Email_Operation_CreatedAt");
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        UpdateAuditFields();
        return base.SaveChanges();
    }

    private void UpdateAuditFields()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTimeOffset.UtcNow;
                    break;

                case EntityState.Modified:
                    entry.Entity.SetUpdatedAt();
                    break;

                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.SoftDelete();
                    break;
            }
        }
    }
}
