using AppTeste.Data;
using AppTeste.Models;
using AppTeste.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AppTeste.Repositorios
{
    public class PedidosRepositorio : IPedidosRepositorio
    {
        private readonly AtividadeDbContext _dbContext;

        public PedidosRepositorio(AtividadeDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PedidosModel> Adicionar(PedidosModel pedidos)
        {
            await _dbContext.Pedidos.AddAsync(pedidos);
            await _dbContext.SaveChangesAsync();

            return pedidos;
        }

        public async Task<bool> Apagar(int id)
        {
            PedidosModel pedidosPorId = await BuscarPorId(id);

            if (pedidosPorId == null)
            {
                throw new Exception("Pedidos não encontrada");
            }

            _dbContext.Pedidos.Remove(pedidosPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<PedidosModel> Atualizar(PedidosModel pedidos, int id)
        {
            PedidosModel pedidosPorId = await BuscarPorId(id);

            if (pedidosPorId == null)
            {
                throw new Exception($"Pedidos do Id: {id} não encontrada.");
            }

            pedidosPorId.usuarioId = pedidos.usuarioId;
            pedidosPorId.EnderecoEntrega = pedidos.EnderecoEntrega;
            pedidosPorId.Status = pedidos.Status;
            pedidosPorId.MetodoPagamento = pedidos.MetodoPagamento;

            _dbContext.Pedidos.Update(pedidos);
            await _dbContext.SaveChangesAsync();

            return pedidosPorId;
        }

        public async Task<PedidosModel> BuscarPorId(int id)
        {
            return await _dbContext.Pedidos.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<PedidosModel>> BuscarTodasPedidos()
        {
            return await _dbContext.Pedidos.ToListAsync();
        }
    }
}
