using AppTeste.Data;
using AppTeste.Models;
using AppTeste.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AppTeste.Repositorios
{
    public class ProdutosRepositorio : IProdutosRepositorio
    {
        private readonly AtividadeDbContext _dbContext;

        public ProdutosRepositorio(AtividadeDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ProdutosModel> Adicionar(ProdutosModel produtos)
        {
            await _dbContext.Produtos.AddAsync(produtos);
            await _dbContext.SaveChangesAsync();

            return produtos;
        }

        public async Task<bool> Apagar(int id)
        {
            ProdutosModel produtosPorId = await BuscarPorId(id);

            if (produtosPorId == null)
            {
                throw new Exception("Produtos não encontrada");
            }

            _dbContext.Produtos.Remove(produtosPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<ProdutosModel> Atualizar(ProdutosModel produtos, int id)
        {
            ProdutosModel produtosPorId = await BuscarPorId(id);

            if (produtosPorId == null)
            {
                throw new Exception($"Produtos do Id: {id} não encontrada.");
            }

            produtosPorId.Nome = produtos.Nome;
            produtosPorId.Descricao = produtos.Descricao;
            produtosPorId.PrecoUnitario = produtos.PrecoUnitario;

            _dbContext.Produtos.Update(produtos);
            await _dbContext.SaveChangesAsync();

            return produtosPorId;
        }

        public async Task<ProdutosModel> BuscarPorId(int id)
        {
            return await _dbContext.Produtos.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<ProdutosModel>> BuscarTodasProdutos()
        {
            return await _dbContext.Produtos.ToListAsync();
        }
    }
}
