using Microsoft.EntityFrameworkCore;
using MinooWebCore.Data.Models;

namespace MinooWebCore.Data;

/// <summary>
/// Maps the existing database schema. This context intentionally does not create or migrate the database.
/// </summary>
public sealed class MinooDbContext(DbContextOptions<MinooDbContext> options) : DbContext(options)
{
    public DbSet<UserModel> Users => Set<UserModel>();
    public DbSet<ReportDefinition> ReportDefinitions => Set<ReportDefinition>();
    public DbSet<ReportDefinitionServer> ReportDefinitionServers => Set<ReportDefinitionServer>();
    public DbSet<ReportParameterDefinition> ReportParameters => Set<ReportParameterDefinition>();
    public DbSet<SoftwareGroup> SoftwareGroups => Set<SoftwareGroup>();
    public DbSet<ReportLevel> ReportLevels => Set<ReportLevel>();
    public DbSet<ParameterType> ParameterTypes => Set<ParameterType>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserModel>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(x => x.UsersKeyId);
        });
        modelBuilder.Entity<UserModel>().Ignore(p => p.VahedeTejariSn);

        modelBuilder.Entity<ReportDefinition>(entity =>
        {
            entity.ToTable("ReportDefinitions");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.SourceType).HasMaxLength(20).IsRequired();
            entity.Property(x => x.ExcelFileName).HasMaxLength(260);
            entity.Property(x => x.ExcelContent).HasColumnType("varbinary(max)");
            entity.Property(x => x.OperationConfigJson).HasColumnType("nvarchar(max)");
            entity.Property(x => x.SpecificServerVahedeTejariSN).HasPrecision(18, 3);
            entity.HasMany(x => x.ServerTargets)
                .WithOne(x => x.Report)
                .HasForeignKey(x => x.ReportDefinitionId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.SoftwareGroup).WithMany(x => x.Reports).HasForeignKey(x => x.SoftwareGroupId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ReportLevel).WithMany(x => x.Reports).HasForeignKey(x => x.ReportLevelId).OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(x => !x.IsDeleted);
            entity.HasIndex(x => x.Name)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0")
                .HasDatabaseName("UX_ReportDefinitions_ActiveName");
            entity.HasMany(x => x.Parameters)
                .WithOne(x => x.Report)
                .HasForeignKey(x => x.ReportDefinitionId)
                .OnDelete(DeleteBehavior.Cascade);
        });


        modelBuilder.Entity<ReportDefinitionServer>(entity =>
        {
            entity.ToTable("ReportDefinitionServers");
            entity.HasKey(x => new { x.ReportDefinitionId, x.VahedeTejariSN });
            entity.Property(x => x.VahedeTejariSN).HasPrecision(18, 3);
            entity.HasIndex(x => x.VahedeTejariSN).HasDatabaseName("IX_ReportDefinitionServers_VahedeTejariSN");
        });

        modelBuilder.Entity<SoftwareGroup>(entity =>
        {
            entity.ToTable("SoftwareGroups");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
            entity.HasData(
                new SoftwareGroup { Id = 1, Name = "مالی", IsActive = true },
                new SoftwareGroup { Id = 2, Name = "انبار و برنامه‌ریزی", IsActive = true },
                new SoftwareGroup { Id = 3, Name = "فروش و توزیع و پخش", IsActive = true });
        });

        modelBuilder.Entity<ReportLevel>(entity =>
        {
            entity.ToTable("ReportLevels");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
            entity.HasData(
                new ReportLevel { Id = 1, Name = "هلدینگ مینو", IsActive = true },
                new ReportLevel { Id = 2, Name = "شرکت قاسم ایران", IsActive = true });
        });


        modelBuilder.Entity<ParameterType>(entity =>
        {
            entity.ToTable("ParameterTypes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Title).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
            entity.HasData(
                new ParameterType { Id = 1, Code = "Text", Title = "متن", IsActive = true },
                new ParameterType { Id = 2, Code = "Number", Title = "عدد", IsActive = true },
                new ParameterType { Id = 3, Code = "Date", Title = "تاریخ", IsActive = true },
                new ParameterType { Id = 5, Code = "ListBox", Title = "لیست‌باکس", RequiresDataSource = true, IsActive = true },
                new ParameterType { Id = 6, Code = "RadioButton", Title = "رادیوباتن", RequiresOptions = true, IsActive = true },
                new ParameterType { Id = 7, Code = "ComboBox", Title = "کمبوباکس تک‌مقداره", RequiresDataSource = true, IsActive = true },
                new ParameterType { Id = 8, Code = "Checkbox", Title = "چک‌باکس", IsActive = true },
                new ParameterType { Id = 9, Code = "Time", Title = "ساعت", IsActive = true },
                new ParameterType { Id = 10, Code = "DateTime", Title = "تاریخ و ساعت", IsActive = true });
        });

        modelBuilder.Entity<ReportParameterDefinition>(entity =>
        {
            entity.ToTable("ReportParameters");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.DisplayName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Type).HasMaxLength(30).IsRequired();
            entity.Property(x => x.CalendarType).HasMaxLength(20);
            entity.Property(x => x.DateFormat).HasMaxLength(20);
            entity.Property(x => x.TimeFormat).HasMaxLength(20);
            entity.Property(x => x.DateTimeSeparator).HasMaxLength(5);
            entity.HasOne(x => x.ParameterType).WithMany(x => x.Parameters).HasForeignKey(x => x.ParameterTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(x => x.DisplayNameField).HasMaxLength(128);
            entity.Property(x => x.ValueField).HasMaxLength(128);
            entity.HasIndex(x => new { x.ReportDefinitionId, x.SortOrder })
                .HasDatabaseName("IX_ReportParameters_ReportDefinitionId");
        });
    }
}
