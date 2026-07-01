using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Kurs.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Loan> Loans { get; set; }

    public virtual DbSet<Publisher> Publishers { get; set; }

    public virtual DbSet<Reader> Readers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlite("Data Source=DB_N.sqlite");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.BookCipher);

            entity.Property(e => e.BookCipher).HasColumnName("Book_cipher");
            entity.Property(e => e.BookName).HasColumnName("Book_name");
            entity.Property(e => e.BookPrice).HasColumnName("Book_price");
            entity.Property(e => e.FirstAuthor).HasColumnName("First_author");
            entity.Property(e => e.NumberOfCopies).HasColumnName("Number_of_copies");
            entity.Property(e => e.PublisherId).HasColumnName("Publisher_id");
            entity.Property(e => e.YearOfPublication).HasColumnName("Year_of_publication");

            entity.HasOne(d => d.Publisher).WithMany(p => p.Books)
                .HasForeignKey(d => d.PublisherId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            entity.HasKey(e => e.LoanId);

            entity.Property(e => e.LoanId).HasColumnName("Loan_id");
            entity.Property(e => e.BookCipher).HasColumnName("Book_cipher");
            entity.Property(e => e.DateOfIssue)
                .HasColumnType("date")
                .HasColumnName("Date_of_issue");
            entity.Property(e => e.ReaderId).HasColumnName("Reader_id");

            entity.HasOne(d => d.BookCipherNavigation).WithMany(p => p.Loans)
                .HasForeignKey(d => d.BookCipher)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Reader).WithMany(p => p.Loans)
                .HasForeignKey(d => d.ReaderId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.Property(e => e.PublisherId).HasColumnName("Publisher_id");
            entity.Property(e => e.PublisherCity).HasColumnName("Publisher_city");
            entity.Property(e => e.PublisherName).HasColumnName("Publisher_name");
        });

        modelBuilder.Entity<Reader>(entity =>
        {
            entity.Property(e => e.ReaderId).HasColumnName("Reader_id");
            entity.Property(e => e.ReaderAddress).HasColumnName("Reader_address");
            entity.Property(e => e.ReaderFullName).HasColumnName("Reader_full_name");
            entity.Property(e => e.ReaderPhone).HasColumnName("Reader_phone");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
