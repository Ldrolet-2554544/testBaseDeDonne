using Demo.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Data
{
    public class DemoDbContext : DbContext
    {
        public DemoDbContext(DbContextOptions<DemoDbContext> options) : base(options)
        {
        }

        public DemoDbContext() : base()
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Gateau> Gateaux { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<GateauIngredient> GateauIngredients { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Chemin : C:\Users\<nom>\Demo\demo.db
                string dbPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "Demo", "demo.db");

                // Crée le fichier si nécessaire
                Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

                // Configure SQLite avec le chemin
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurations des relations Fluent API (manipulation du mappage)
            modelBuilder.Entity<Client>()
                .HasMany(c => c.Gateaux)
                .WithOne(g => g.Client)
                .HasForeignKey(g => g.ClientId)
                .OnDelete(DeleteBehavior.SetNull);

            // Relation N:M Gâteau – Ingrédient avec attributs d'association
            //      Cascade est le comportement par défaut ici, car les clés étrangères
            //      sont non nullables (relation obligatoire). On l'écrit quand même pour la clarté :
            //      supprimer un gâteau ou un ingrédient supprime seulement ses liens (GateauIngredient).
            modelBuilder.Entity<Gateau>()
                .HasMany(g => g.GateauIngredients)
                .WithOne(gi => gi.Gateau)
                .HasForeignKey(gi => gi.GateauId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Ingredient>()
                .HasMany(g => g.GateauIngredients)
                .WithOne(gi => gi.Ingredient)
                .HasForeignKey(gi => gi.IngredientId)
                .OnDelete(DeleteBehavior.Cascade);

            // Clé primaire composée : un même ingrédient une seule fois par gâteau
            modelBuilder.Entity<GateauIngredient>()
                .HasKey(gi => new { gi.GateauId, gi.IngredientId });

            // Unite est un enum. On souhaite stocker le nom de l'unité (ex: "Gramme") au
            // lieu de sa position (0) dans la base de données
            modelBuilder.Entity<GateauIngredient>()
                .Property(gi => gi.Unite)
                .HasConversion<string>();
        }
    }
}
