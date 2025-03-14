using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using CMSproject1.ViewModel;

namespace CMSproject1.Models
{
    public partial class CMStablesContext : DbContext
    {
        public CMStablesContext()
        {
        }

        public CMStablesContext(DbContextOptions<CMStablesContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Cargo> Cargos { get; set; } = null!;
        public virtual DbSet<CargoDetail> CargoDetails { get; set; } = null!;
        public virtual DbSet<Product> Products { get; set; } = null!;

//        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//        {
//            if (!optionsBuilder.IsConfigured)
//            {
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
//                optionsBuilder.UseSqlServer("Server=LIN-11D0T93\\SQLEXPRESS;Database=CMStables;Trusted_Connection=True;TrustServerCertificate=True");
//            }
//        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cargo>(entity =>
            {
                entity.Property(e => e.BookingDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.BookingStatus)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('Pending')");

                entity.Property(e => e.CargoType).HasMaxLength(50);

                entity.Property(e => e.DestinationLocation).HasMaxLength(255);

                entity.Property(e => e.EstimatedArrival).HasColumnType("datetime");

                entity.Property(e => e.SourceLocation).HasMaxLength(255);
            });

            modelBuilder.Entity<CargoDetail>(entity =>
            {
                entity.HasKey(e => e.BookingId)
                    .HasName("PK__CargoDet__73951AED784431AC");

                entity.Property(e => e.TotalPrice).HasColumnType("money");

                entity.HasOne(d => d.Cargo)
                    .WithMany(p => p.CargoDetails)
                    .HasForeignKey(d => d.CargoId)
                    .HasConstraintName("FK__CargoDeta__Cargo__6477ECF3");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.CargoDetails)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK__CargoDeta__Produ__6383C8BA");
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Price).HasColumnType("money");

                entity.Property(e => e.ProductName).HasMaxLength(255);

                entity.Property(e => e.ProductType).HasMaxLength(255);

                entity.Property(e => e.Weight).HasColumnType("decimal(10, 2)");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

        public DbSet<CMSproject1.ViewModel.CargoViewModel>? CargoViewModel { get; set; }

        public DbSet<CMSproject1.ViewModel.UserViewModel>? UserViewModel { get; set; }
    }
}
