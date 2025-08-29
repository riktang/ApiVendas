using AppTeste.Models;
using AppTeste.Repositorios.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppTeste.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutosRepositorio _produtosRepositorio;

        public ProdutosController(IProdutosRepositorio produtosRepositorio)
        {
            _produtosRepositorio = produtosRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProdutosModel>>> BuscarTodasProdutos()
        {
            List<ProdutosModel> produtos = await _produtosRepositorio.BuscarTodasProdutos();
            return Ok(produtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProdutosModel>> BuscarPorId(int id)
        {
            ProdutosModel produto = await _produtosRepositorio.BuscarPorId(id);
            return Ok(produto);
        }

        [HttpPost]
        public async Task<ActionResult<ProdutosModel>> Adicionar([FromBody] ProdutosModel produtoModel)
        {
            ProdutosModel produto = await _produtosRepositorio.Adicionar(produtoModel);
            return Ok(produto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProdutosModel>> Atualizar(int id, [FromBody] ProdutosModel produtoModel)
        {
            produtoModel.Id = id;
            ProdutosModel produto = await _produtosRepositorio.Atualizar(produtoModel, id);
            return Ok(produto);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ProdutosModel>> Apagar(int id)
        {
            bool apagado = await _produtosRepositorio.Apagar(id);
            return Ok(apagado);
        }
    }
}
