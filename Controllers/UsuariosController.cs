using AppTeste.Models;
using AppTeste.Repositorios.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppTeste.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuariosRepositorio _usuarioRepositorio;

        public UsuarioController(IUsuariosRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<UsuariosModel>>> BuscarTodasUsuarios()
        {
            List<UsuariosModel> usuarios = await _usuarioRepositorio.BuscarTodasUsuarios();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UsuariosModel>> BuscarPorId(int id)
        {
            UsuariosModel usuario = await _usuarioRepositorio.BuscarPorId(id);
            return Ok(usuario);
        }

        [HttpPost]
        public async Task<ActionResult<UsuariosModel>> Adicionar([FromBody] UsuariosModel usuarioModel)
        {
            UsuariosModel usuario = await _usuarioRepositorio.Adicionar(usuarioModel);
            return Ok(usuario);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UsuariosModel>> Atualizar(int id, [FromBody] UsuariosModel usuarioModel)
        {
            usuarioModel.Id = id;
            UsuariosModel usuario = await _usuarioRepositorio.Atualizar(usuarioModel, id);
            return Ok(usuario);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<UsuariosModel>> Apagar(int id)
        {
            bool apagado = await _usuarioRepositorio.Apagar(id);
            return Ok(apagado);
        }
    }
}
