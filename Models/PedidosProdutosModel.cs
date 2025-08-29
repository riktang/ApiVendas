namespace AppTeste.Models
{
    public class PedidosProdutosModel
    {
        public int Id { get; set; }
        public int produtoId { get; set; }
        public ProdutosModel Produto { get; set; }
        public int pedidoId { get; set; }
        public PedidosModel Pedido { get; set; }
        public int Quantidade { get; set; }
        public int PrecoUnitario { get; set; }
    }
}
