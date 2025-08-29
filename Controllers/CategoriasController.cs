using AppTeste.Models;
using AppTeste.Repositorios.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppTeste.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriasRepositorio _categoriaRepositorio;

        public CategoriasController(ICategoriasRepositorio categoriaRepositorio)
        {
            _categoriaRepositorio = categoriaRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<CategoriasModel>>> BuscarTodasCategorias()
        {
            List<CategoriasModel> categoriass = await _categoriaRepositorio.BuscarTodasCategorias();
            return Ok(categoriass);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriasModel>> BuscarPorId(int id)
        {
            CategoriasModel categorias = await _categoriaRepositorio.BuscarPorId(id);
            return Ok(categorias);
        }

        [HttpPost]
        public async Task<ActionResult<CategoriasModel>> Adicionar([FromBody] CategoriasModel categoriasModel)
        {
            CategoriasModel categorias = await _categoriaRepositorio.Adicionar(categoriasModel);
            return Ok(categorias);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CategoriasModel>> Atualizar(int id, [FromBody] CategoriasModel categoriasModel)
        {
            categoriasModel.Id = id;
            CategoriasModel categorias = await _categoriaRepositorio.Atualizar(categoriasModel, id);
            return Ok(categorias);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<CategoriasModel>> Apagar(int id)
        {
            bool apagado = await _categoriaRepositorio.Apagar(id);
            return Ok(apagado);
        }
    }
}
