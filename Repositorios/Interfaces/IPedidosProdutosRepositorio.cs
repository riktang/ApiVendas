using AppTeste.Models;

namespace AppTeste.Repositorios.Interfaces
{
    public interface IPedidosProdutosRepositorio
    {
        Task<List<PedidosProdutosModel>> BuscarTodasPedidosProdutos();
        Task<PedidosProdutosModel> BuscarPorId(int id);
        Task<PedidosProdutosModel> Adicionar(PedidosProdutosModel pedidosprodutos);
        Task<PedidosProdutosModel> Atualizar(PedidosProdutosModel pedidosprodutos, int id);
        Task<bool> Apagar(int id);
    }
}
