using MagicBox.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MagicBox.Infrastructure.Persistence;

public class MagicBoxDbContext : DbContext
{
    public MagicBoxDbContext(DbContextOptions<MagicBoxDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<TemplateFile> TemplateFiles => Set<TemplateFile>();
    public DbSet<TemplateSheet> TemplateSheets => Set<TemplateSheet>();
    public DbSet<TemplateField> TemplateFields => Set<TemplateField>();
    public DbSet<MappingTemplate> MappingTemplates => Set<MappingTemplate>();
    public DbSet<FieldMapping> FieldMappings => Set<FieldMapping>();
    public DbSet<LoadJob> LoadJobs => Set<LoadJob>();
    public DbSet<JobResultRow> JobResultRows => Set<JobResultRow>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Customer>().HasIndex(x => x.Code).IsUnique();

        b.Entity<TemplateFile>()
            .HasMany(x => x.Sheets).WithOne(x => x.TemplateFile!)
            .HasForeignKey(x => x.TemplateFileId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<TemplateSheet>()
            .HasMany(x => x.Fields).WithOne(x => x.TemplateSheet!)
            .HasForeignKey(x => x.TemplateSheetId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<MappingTemplate>()
            .HasMany(x => x.FieldMappings).WithOne(x => x.MappingTemplate!)
            .HasForeignKey(x => x.MappingTemplateId).OnDelete(DeleteBehavior.Cascade);

        // A customer reuses one mapping per target sheet.
        b.Entity<MappingTemplate>()
            .HasIndex(x => new { x.CustomerId, x.TemplateSheetId });

        b.Entity<LoadJob>()
            .HasMany(x => x.Results).WithOne(x => x.LoadJob!)
            .HasForeignKey(x => x.LoadJobId).OnDelete(DeleteBehavior.Cascade);

        // Store enums as readable strings.
        b.Entity<TemplateField>().Property(x => x.Required).HasConversion<string>();
        b.Entity<TemplateField>().Property(x => x.DataType).HasConversion<string>();
        b.Entity<FieldMapping>().Property(x => x.SourceKind).HasConversion<string>();
        b.Entity<LoadJob>().Property(x => x.Operation).HasConversion<string>();
        b.Entity<LoadJob>().Property(x => x.Status).HasConversion<string>();
        b.Entity<JobResultRow>().Property(x => x.Status).HasConversion<string>();
    }
}
