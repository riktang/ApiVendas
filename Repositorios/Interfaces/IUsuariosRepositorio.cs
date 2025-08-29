using AppTeste.Models;

namespace AppTeste.Repositorios.Interfaces
{
    public interface IUsuariosRepositorio
    {
        Task<List<UsuariosModel>> BuscarTodasUsuarios();
        Task<UsuariosModel> BuscarPorId(int id);
        Task<UsuariosModel> Adicionar(UsuariosModel usuarios);
        Task<UsuariosModel> Atualizar(UsuariosModel usuarios, int id);
        Task<bool> Apagar(int id);
    }
}
