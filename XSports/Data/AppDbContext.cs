using Microsoft.EntityFrameworkCore;
using XSports.Models;

namespace XSports.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Movimentacao> Movimentacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movimentacao>()
                .HasKey(m => m.IdMovimentacao);

            modelBuilder.Entity<Movimentacao>()
                .HasOne(m => m.Produto)
                .WithMany()
                .HasForeignKey(m => m.IdProduto)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Produto>()
                .HasKey(p => p.IdProduto);

            modelBuilder.Entity<Usuario>()
                .HasKey(u => u.IdUsuario);

            base.OnModelCreating(modelBuilder);
        }
    }
}
