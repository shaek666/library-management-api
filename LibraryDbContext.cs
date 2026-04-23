using Microsoft.EntityFrameworkCore;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
        
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(new AuditInterceptor());
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title)
                .HasMaxLength(150);
            entity.Property(e => e.Author);
            entity.Property(e => e.ISBN)
                .IsRequired();
            entity.HasIndex(e => e.ISBN)
                .IsUnique();
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName);
            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(200);
            entity.HasIndex(e => e.Email)
                .IsUnique();
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.BorrowedAt);
            entity.Property(e => e.DueDate);
        });

        modelBuilder.Entity<Loan>()
            .HasOne(b => b.Book)
            .WithMany()
            .HasForeignKey(bi => bi.BookId);

        modelBuilder.Entity<Loan>()
            .HasOne(m => m.Member)
            .WithMany()
            .HasForeignKey(mi => mi.MemberId);

        modelBuilder.Entity<Member>().HasQueryFilter(ia => ia.IsActive);

        modelBuilder.Entity<AuditLog>(entity =>
        {
           entity.HasKey(e => e.Id);
           entity.Property(e => e.EntityName);
           entity.Property(e => e.Action);
           entity.Property(e => e.OccurredAt); 
        });

        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Book> Books { get; set; }
    public DbSet<Member> Members { get; set; }

    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Loan> Loans { get; set; }
}