using Microsoft.EntityFrameworkCore;
using SecureNotes.Domain.Entities;

namespace SecureNotes.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<AppNotification> Notifications => Set<AppNotification>();
    public DbSet<RetroBoard> RetroBoards => Set<RetroBoard>();
    public DbSet<RetroCard> RetroCards => Set<RetroCard>();
    public DbSet<RetroVote> RetroVotes => Set<RetroVote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Email).HasMaxLength(256).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(x => x.DisplayName).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Note>(entity =>
        {
            entity.ToTable("Notes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Content).HasMaxLength(10_000).IsRequired();
            entity.Property(x => x.Tags).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => x.UserId);
            entity.HasOne(x => x.User)
                .WithMany(x => x.Notes)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AppNotification>(entity =>
        {
            entity.ToTable("Notifications");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Message).HasMaxLength(1000).IsRequired();
            entity.Property(x => x.Kind).HasMaxLength(32).IsRequired();
            entity.HasIndex(x => x.UserId);
            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RetroBoard>(entity =>
        {
            entity.ToTable("RetroBoards");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(120).IsRequired();
            entity.Property(x => x.JoinCode).HasMaxLength(12).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(32).IsRequired();
            entity.HasIndex(x => x.JoinCode).IsUnique();
            entity.HasIndex(x => x.OwnerId);
            entity.HasOne(x => x.Owner)
                .WithMany()
                .HasForeignKey(x => x.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RetroCard>(entity =>
        {
            entity.ToTable("RetroCards");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ColumnKey).HasMaxLength(32).IsRequired();
            entity.Property(x => x.Text).HasMaxLength(500).IsRequired();
            entity.Property(x => x.AuthorName).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => x.BoardId);
            entity.HasOne(x => x.Board)
                .WithMany(x => x.Cards)
                .HasForeignKey(x => x.BoardId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RetroVote>(entity =>
        {
            entity.ToTable("RetroVotes");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.CardId, x.UserId }).IsUnique();
            entity.HasOne(x => x.Card)
                .WithMany(x => x.Votes)
                .HasForeignKey(x => x.CardId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}