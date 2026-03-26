using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using StudyPractice.Models;

namespace StudyPractice.Context;

public partial class DemoContext : DbContext
{
    public DemoContext()
    {
    }

    public DemoContext(DbContextOptions<DemoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Partner> Partners { get; set; }

    public virtual DbSet<Partnertype> Partnertypes { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=demo;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Partner>(entity =>
        {
            entity.HasKey(e => e.Partnerid).HasName("PK__Partner__6E89D54C6E9EBF78");

            entity.ToTable("Partner");

            entity.Property(e => e.Partnerid).HasColumnName("partnerid");
            entity.Property(e => e.Address)
                .HasMaxLength(300)
                .HasColumnName("address");
            entity.Property(e => e.Dirname)
                .HasMaxLength(200)
                .HasColumnName("dirname");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.Partnertypeid).HasColumnName("partnertypeid");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.Rating).HasColumnName("rating");

            entity.HasOne(d => d.Partnertype).WithMany(p => p.Partners)
                .HasForeignKey(d => d.Partnertypeid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Partner__partner__3A81B327");
        });

        modelBuilder.Entity<Partnertype>(entity =>
        {
            entity.HasKey(e => e.Partnertypeid).HasName("PK__Partnert__FA5E8034FA7F96EA");

            entity.ToTable("Partnertype");

            entity.Property(e => e.Partnertypeid).HasColumnName("partnertypeid");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Productid).HasName("PK__Product__2D172D32087089DB");

            entity.ToTable("Product");

            entity.Property(e => e.Productid).HasColumnName("productid");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.Stackcount).HasColumnName("stackcount");
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.Saleid).HasName("PK__Sale__FAEFF92D7D5D566B");

            entity.ToTable("Sale");

            entity.Property(e => e.Saleid).HasColumnName("saleid");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Partnerid).HasColumnName("partnerid");

            entity.HasOne(d => d.Partner).WithMany(p => p.Sales)
                .HasForeignKey(d => d.Partnerid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Sale__partnerid__403A8C7D");

            entity.HasMany(d => d.Products).WithMany(p => p.Sales)
                .UsingEntity<Dictionary<string, object>>(
                    "SaleProduct",
                    r => r.HasOne<Product>().WithMany()
                        .HasForeignKey("Productid")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__SaleProdu__produ__440B1D61"),
                    l => l.HasOne<Sale>().WithMany()
                        .HasForeignKey("Saleid")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__SaleProdu__salei__4316F928"),
                    j =>
                    {
                        j.HasKey("Saleid", "Productid").HasName("PK__SaleProd__C83E8BFECB6086EF");
                        j.ToTable("SaleProduct");
                        j.IndexerProperty<int>("Saleid").HasColumnName("saleid");
                        j.IndexerProperty<int>("Productid").HasColumnName("productid");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
