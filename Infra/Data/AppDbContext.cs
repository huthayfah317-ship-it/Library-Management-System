using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Infra.Identity;

namespace Infra.Data;

public class AppDbContext : IdentityDbContext
                               <ApplicationUser,
                               IdentityRole<int>,
                               int>
{
public AppDbContext(DbContextOptions<AppDbContext> options)
: base(options)
{
}

public DbSet<Book> Books{get;set;} =null!;

public DbSet<Author> Authors{get;set;} = null!;

public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Book>()
        .HasOne(b => b.Author)
        .WithMany(a => a.Books)
        .HasForeignKey(b => b.AuthorId)
        .OnDelete(DeleteBehavior.Restrict);
    
    modelBuilder.Entity<RefreshToken>()
    .HasOne(x => x.User)
    .WithMany()
    .HasForeignKey(x => x.UserId)
    .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<RefreshToken>()
    .HasIndex(x => x.TokenHash)
    .IsUnique();      
        
}

}