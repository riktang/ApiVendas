using AppTeste.Models;

namespace AppTeste.Repositorios.Interfaces
{
    public interface IPedidosRepositorio
    {
        Task<List<PedidosModel>> BuscarTodasPedidos();
        Task<PedidosModel> BuscarPorId(int id);
        Task<PedidosModel> Adicionar(PedidosModel pedidos);
        Task<PedidosModel> Atualizar(PedidosModel pedidos, int id);
        Task<bool> Apagar(int id);
    }
}
