using AppTeste.Data;
using AppTeste.Models;
using AppTeste.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AppTeste.Repositorios
{
    public class UsuariosRepositorio : IUsuariosRepositorio
    {
        private readonly AtividadeDbContext _dbContext;

        public UsuariosRepositorio(AtividadeDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<UsuariosModel> Adicionar(UsuariosModel usuarios)
        {
            await _dbContext.Usuarios.AddAsync(usuarios);
            await _dbContext.SaveChangesAsync();

            return usuarios;
        }

        public async Task<bool> Apagar(int id)
        {
            UsuariosModel usuariosPorId = await BuscarPorId(id);

            if (usuariosPorId == null)
            {
                throw new Exception("Usuarios não encontrada");
            }

            _dbContext.Usuarios.Remove(usuariosPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<UsuariosModel> Atualizar(UsuariosModel usuarios, int id)
        {
            UsuariosModel usuariosPorId = await BuscarPorId(id);

            if (usuariosPorId == null)
            {
                throw new Exception($"Usuarios do Id: {id} não encontrada.");
            }

            usuariosPorId.Nome = usuarios.Nome;
            usuariosPorId.Email = usuarios.Email;
            usuariosPorId.DataNascimento = usuarios.DataNascimento;

            _dbContext.Usuarios.Update(usuarios);
            await _dbContext.SaveChangesAsync();

            return usuariosPorId;
        }

        public async Task<UsuariosModel> BuscarPorId(int id)
        {
            return await _dbContext.Usuarios.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<UsuariosModel>> BuscarTodasUsuarios()
        {
            return await _dbContext.Usuarios.ToListAsync();
        }
    }
}
