using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using AppTeste.Models;

namespace AppTeste.Data.Map
{
    public class PedidosMap : IEntityTypeConfiguration<PedidosModel>
    {
        public void Configure(EntityTypeBuilder<PedidosModel> builder)
        {
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.usuarioId).IsRequired();
            builder.Property(x => x.EnderecoEntrega).IsRequired().HasMaxLength(1000);
            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.MetodoPagamento).IsRequired().HasMaxLength(255);
        }
    }
}
