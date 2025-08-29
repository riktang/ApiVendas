using AppTeste.Models;

namespace AppTeste.Repositorios.Interfaces
{
    public interface IProdutosRepositorio
    {
        Task<List<ProdutosModel>> BuscarTodasProdutos();
        Task<ProdutosModel> BuscarPorId(int id);
        Task<ProdutosModel> Adicionar(ProdutosModel produtos);
        Task<ProdutosModel> Atualizar(ProdutosModel produtos, int id);
        Task<bool> Apagar(int id);
    }
}
