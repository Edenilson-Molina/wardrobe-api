using Wardrobe.Application.Dtos.Pedidos;

namespace Wardrobe.Application.Interfaces;

public interface IFichaPedidoPdfGenerator
{
    byte[] GenerarFichaPedido(PedidoDetalleResponse pedido);
}
