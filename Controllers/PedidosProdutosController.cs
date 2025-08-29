using AppTeste.Models;
using AppTeste.Repositorios.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppTeste.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosProdutosController : ControllerBase
    {
        private readonly IPedidosProdutosRepositorio _pedidosprodutoRepositorio;

        public PedidosProdutosController(IPedidosProdutosRepositorio pedidosprodutoRepositorio)
        {
            _pedidosprodutoRepositorio = pedidosprodutoRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<PedidosProdutosModel>>> BuscarTodasPedidosProdutos()
        {
            List<PedidosProdutosModel> pedidosprodutoss = await _pedidosprodutoRepositorio.BuscarTodasPedidosProdutos();
            return Ok(pedidosprodutoss);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PedidosProdutosModel>> BuscarPorId(int id)
        {
            PedidosProdutosModel pedidosprodutos = await _pedidosprodutoRepositorio.BuscarPorId(id);
            return Ok(pedidosprodutos);
        }

        [HttpPost]
        public async Task<ActionResult<PedidosProdutosModel>> Adicionar([FromBody] PedidosProdutosModel pedidosprodutoModel)
        {
            PedidosProdutosModel pedidosprodutos = await _pedidosprodutoRepositorio.Adicionar(pedidosprodutoModel);
            return Ok(pedidosprodutos);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PedidosProdutosModel>> Atualizar(int id, [FromBody] PedidosProdutosModel pedidosprodutoModel)
        {
            pedidosprodutoModel.Id = id;
            PedidosProdutosModel pedidosprodutos = await _pedidosprodutoRepositorio.Atualizar(pedidosprodutoModel, id);
            return Ok(pedidosprodutos);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<PedidosProdutosModel>> Apagar(int id)
        {
            bool apagado = await _pedidosprodutoRepositorio.Apagar(id);
            return Ok(apagado);
        }
    }
}
