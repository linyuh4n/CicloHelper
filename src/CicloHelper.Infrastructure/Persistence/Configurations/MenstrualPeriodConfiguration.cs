using CicloHelper.Domain.MenstrualTracking;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CicloHelper.Infrastructure.Persistence.Configurations;

public sealed class MenstrualPeriodConfiguration : IEntityTypeConfiguration<MenstrualPeriod>
{
    public void Configure(EntityTypeBuilder<MenstrualPeriod> builder)
    {
        builder.ToTable("MenstrualPeriods");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.UserId)
            .IsRequired();

        builder.Property(e => e.StartDate)
            .IsRequired()
            .HasColumnType("date");

        builder.Property(e => e.EndDate)
            .HasColumnType("date");

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt);

        builder.Property(e => e.DeletedAt);

        builder.Property(e => e.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasIndex(e => new { e.UserId, e.StartDate })
            .HasDatabaseName("IX_MenstrualPeriods_UserId_StartDate");

        builder.HasIndex(e => new { e.UserId, e.IsDeleted })
            .HasDatabaseName("IX_MenstrualPeriods_UserId_IsDeleted");
    }
}
