using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Philospoher_Database.Models;

public partial class PhilosophersContext : DbContext
{
    public PhilosophersContext()
    {
    }

    public PhilosophersContext(DbContextOptions<PhilosophersContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Philosopher> Philosophers { get; set; }

    public virtual DbSet<PhilospohySchool> PhilospohySchools { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localDb)\\MSSQLLocalDb;Database=Philosophers ;Trusted_Connection=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.BookId).HasName("PK__Books__3DE0C2271CD86C51");

            entity.Property(e => e.BookId).HasColumnName("BookID");
            entity.Property(e => e.PhilosopherId).HasColumnName("PhilosopherID");
            entity.Property(e => e.Title).HasMaxLength(100);

            entity.HasOne(d => d.Philosopher).WithMany(p => p.Books)
                .HasForeignKey(d => d.PhilosopherId)
                .HasConstraintName("FK__Books__Philosoph__3E52440B");
        });

        modelBuilder.Entity<Philosopher>(entity =>
        {
            entity.HasKey(e => e.PhilosopherId).HasName("PK__Philosop__9CBDC0CD524713C8");

            entity.Property(e => e.PhilosopherId).HasColumnName("PhilosopherID");
            entity.Property(e => e.CaouseOfDeath).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.PhilosphySchoolId).HasColumnName("PhilosphySchoolID");
            entity.Property(e => e.PlaceOfBirth).HasMaxLength(50);
            entity.Property(e => e.PlaceOfDeath).HasMaxLength(50);

            entity.HasOne(d => d.PhilosphySchool).WithMany(p => p.Philosophers)
                .HasForeignKey(d => d.PhilosphySchoolId)
                .HasConstraintName("FK__Philosoph__Philo__3B75D760");
        });

        modelBuilder.Entity<PhilospohySchool>(entity =>
        {
            entity.HasKey(e => e.PhilosophySchoolId).HasName("PK__Philospo__249AE7B7BEE9F0D8");

            entity.Property(e => e.PhilosophySchoolId).HasColumnName("PhilosophySchoolID");
            entity.Property(e => e.LocatedIn).HasMaxLength(50);
            entity.Property(e => e.SchoolName).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
