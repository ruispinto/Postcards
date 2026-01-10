using Postcards.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Postcards.DataAccess.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Border> Borders { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Coloration> Colorations { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<Orientation> Orientations { get; set; }
        public DbSet<Serie> Series { get; set; }
        public DbSet<Shape> Shapes { get; set; }
        public DbSet<Size> Sizes { get; set; }
        public DbSet<CardIdent> CardIdents { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<CardPuzzle> CardPuzzles { get; set; }
        public DbSet<UserCollection> UserCollections { get; set; }

        public DbSet<AppUseInfo> AppUseInfo { get; set; }   // Use only to log user login info

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Border>().HasData(
                new Border { BorderId = 1, Name = "Liso", NameEn = "Smooth" },
                new Border { BorderId = 2, Name = "Recortado", NameEn = "Clipped" }
                );

            modelBuilder.Entity<Material>().HasData(
                new Material { MatId = 1, Name = "Côco", NameEn = "Coconut" },
                new Material { MatId = 2, Name = "Cortiça", NameEn = "Cork" },
                new Material { MatId = 3, Name = "Metal/Cobre", NameEn = "Metal/Copper" },
                new Material { MatId = 4, Name = "Papel/Cardtão", NameEn = "Paper/Cardboard" },
                new Material { MatId = 5, Name = "Azulejo/Cerâmica", NameEn = "Tile/Ceramics" },
                new Material { MatId = 6, Name = "Madeira", NameEn = "Wood" }
                );

            modelBuilder.Entity<Orientation>().HasData(
                new Orientation { OrientId = 1, Name = "Horizontal", NameEn = "Horizontal" },
                new Orientation { OrientId = 2, Name = "Vertical", NameEn = "Vertical" },
                new Orientation { OrientId = 3, Name = "Horizontal/Vertical", NameEn = "Horizontal/Vertical" },
                new Orientation { OrientId = 4, Name = "Nenhuma", NameEn = "None" }
                );

            modelBuilder.Entity<Size>().HasData(
                new Size { SizeId = 1, Name = "Regular", NameEn = "Regular" },
                new Size { SizeId = 2, Name = "Grande", NameEn = "Big" },
                new Size { SizeId = 3, Name = "Pequeno", NameEn = "Small" },
                new Size { SizeId = 4, Name = "Redondo", NameEn = "Round" },
                new Size { SizeId = 5, Name = "Quadrado", NameEn = "Square" },
                new Size { SizeId = 6, Name = "N/D", NameEn = "N/A" }
                );

            modelBuilder.Entity<Shape>().HasData(
                new Shape { ShapeId = 1, Name = "Rectangular", NameEn = "Rectangular" },
                new Shape { ShapeId = 2, Name = "Redondo", NameEn = "Rounded" },
                new Shape { ShapeId = 3, Name = "Quadrado", NameEn = "Squared" },
                new Shape { ShapeId = 4, Name = "Flôr", NameEn = "Flower" },
                new Shape { ShapeId = 5, Name = "Triangular", NameEn = "Triangular" }
                );

            modelBuilder.Entity<Coloration>().HasData(
                new Coloration { ColorId = 1, Name = "Colorido", NameEn = "Colored" },
                new Coloration { ColorId = 2, Name = "Preto & Branco", NameEn = "Black & White" },
                new Coloration { ColorId = 3, Name = "Sépia", NameEn = "Sepia" },
                new Coloration { ColorId = 4, Name = "Outra", NameEn = "Other" }
                );

            base.OnModelCreating(modelBuilder);
        }
    }
}
