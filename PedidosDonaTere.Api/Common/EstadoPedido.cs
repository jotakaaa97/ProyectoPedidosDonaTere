namespace PedidosDonaTere.Api.Common
{
    public class EstadoPedido
    {
        public const string Pendiente = "Pendiente";
        public const string Entregado = "Entregado";
        public const string Cancelado = "Cancelado";

        public static readonly string[] Todos =
        [
            Pendiente,
            Entregado,
            Cancelado
        ];
    }
}