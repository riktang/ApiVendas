using AppTeste.Data;
using AppTeste.Models;
using AppTeste.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AppTeste.Repositorios
{
    public class PedidosProdutosRepositorio : IPedidosProdutosRepositorio
    {
        private readonly AtividadeDbContext _dbContext;

        public PedidosProdutosRepositorio(AtividadeDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PedidosProdutosModel> Adicionar(PedidosProdutosModel pedidosprodutos)
        {
            await _dbContext.PedidosProdutos.AddAsync(pedidosprodutos);
            await _dbContext.SaveChangesAsync();

            return pedidosprodutos;
        }

        public async Task<bool> Apagar(int id)
        {
            PedidosProdutosModel pedidosprodutosPorId = await BuscarPorId(id);

            if (pedidosprodutosPorId == null)
            {
                throw new Exception("PedidosProdutos não encontrada");
            }

            _dbContext.PedidosProdutos.Remove(pedidosprodutosPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<PedidosProdutosModel> Atualizar(PedidosProdutosModel pedidosprodutos, int id)
        {
            PedidosProdutosModel pedidosprodutosPorId = await BuscarPorId(id);

            if (pedidosprodutosPorId == null)
            {
                throw new Exception($"PedidosProdutos do Id: {id} não encontrada.");
            }

            pedidosprodutosPorId.produtoId = pedidosprodutos.produtoId;
            pedidosprodutosPorId.pedidoId = pedidosprodutos.pedidoId;
            pedidosprodutosPorId.Quantidade = pedidosprodutos.Quantidade;
            pedidosprodutosPorId.PrecoUnitario = pedidosprodutos.PrecoUnitario;
            //pedidosprodutosPorId.UsuarioId = pedidosprodutos.UsuarioId;

            _dbContext.PedidosProdutos.Update(pedidosprodutos);
            await _dbContext.SaveChangesAsync();

            return pedidosprodutosPorId;
        }

        public async Task<PedidosProdutosModel> BuscarPorId(int id)
        {
            return await _dbContext.PedidosProdutos.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<PedidosProdutosModel>> BuscarTodasPedidosProdutos()
        {
            return await _dbContext.PedidosProdutos.ToListAsync();
        }
    }
}
