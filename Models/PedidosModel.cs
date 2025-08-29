namespace AppTeste.Models
{
    public class PedidosModel
    {
        public int Id { get; set; }
        public int usuarioId { get; set; }
        public UsuariosModel Usuario { get; set; }
        public string EnderecoEntrega { get; set; }
        public bool Status { get; set; }
        public string MetodoPagamento { get; set; }
    }
}
