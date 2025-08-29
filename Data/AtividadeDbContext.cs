using Microsoft.EntityFrameworkCore;
using AppTeste.Data.Map;
using AppTeste.Models;

namespace AppTeste.Data
{
    public class AtividadeDbContext : DbContext
    {
        public AtividadeDbContext(DbContextOptions<AtividadeDbContext> options)
        : base(options)
        {
        }

        public DbSet<CategoriasModel> Categorias { get; set; }
        public DbSet<PedidosModel> Pedidos { get; set; }
        public DbSet<PedidosProdutosModel> PedidosProdutos { get; set; }
        public DbSet<ProdutosModel> Produtos { get; set; }
        public DbSet<UsuariosModel> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuariosMap());
            modelBuilder.ApplyConfiguration(new PedidosMap());
            modelBuilder.ApplyConfiguration(new PedidosProdutosMap());
            modelBuilder.ApplyConfiguration(new ProdutosMap());
            modelBuilder.ApplyConfiguration(new CategoriasMap());

            base.OnModelCreating(modelBuilder);
        }
    }
}
