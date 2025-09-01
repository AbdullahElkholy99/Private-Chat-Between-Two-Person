using Chatting.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Chatting.Data;

public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

   
   

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }
    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserConnection>()
          .HasKey(uc => uc.Id);

        modelBuilder.Entity<UserConnection>()
            .HasOne(uc => uc.User)
            .WithMany(u => u.Connections)
            .HasForeignKey(uc => uc.UserId);

        // Define the schema name
        string schema = "Identity";

        // Map Identity tables to the custom schema
        modelBuilder.Entity<User>().ToTable("AspNetUsers", schema: "identity");

        modelBuilder.Entity<IdentityRole<Guid>>(entity =>
        {
            entity.ToTable(name: "AspNetRoles", schema: schema);
        });

        modelBuilder.Entity<IdentityUserRole<Guid>>(entity =>
        {
            entity.ToTable(name: "AspNetUserRoles", schema: schema);
        });

        modelBuilder.Entity<IdentityUserClaim<Guid>>(entity =>
        {
            entity.ToTable(name: "AspNetUserClaims", schema: schema);
        });

        modelBuilder.Entity<IdentityUserLogin<Guid>>(entity =>
        {
            entity.ToTable(name: "AspNetUserLogins", schema: schema);
        });

        modelBuilder.Entity<IdentityRoleClaim<Guid>>(entity =>
        {
            entity.ToTable(name: "AspNetRoleClaims", schema: schema);
        });

        modelBuilder.Entity<IdentityUserToken<Guid>>(entity =>
        {
            entity.ToTable(name: "AspNetUserTokens", schema: schema);
        });


        modelBuilder.Entity<User>().HasKey(x => x.Id);

    }
    public DbSet<UserConnection> UserConnections { get; set; }
    public DbSet<Message> Messages { get; set; }
}
