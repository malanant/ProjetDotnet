using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVCWebApp.Models;

namespace MVCWebApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Voiture> Voitures { get; set; } = null!;
        public DbSet<Article> Article { get; set; } = null!;
        public DbSet<Commentaire> Commentaire { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Voiture>().ToTable("Voitures");
            builder.Entity<Article>().ToTable("Articles");
            builder.Entity<Commentaire>().ToTable("Commentaires");

            // Relation Article -> IdentityUser (Auteur)
            builder.Entity<Article>()
                .HasOne<IdentityUser>(a => a.Auteur)
                .WithMany() // pas de collection inverse sur IdentityUser ici
                .HasForeignKey(a => a.AuteurId)
                .OnDelete(DeleteBehavior.SetNull);

            // Relation Commentaire <-> Article
            builder.Entity<Commentaire>()
                .HasOne(c => c.Article)
                .WithMany(a => a.Commentaires)
                .HasForeignKey(c => c.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}