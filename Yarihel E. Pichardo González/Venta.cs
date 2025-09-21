using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yarihel_E.Pichardo_González
{
    internal class Venta
    {
    }
}
public class Venta
{
    public Cliente Cliente { get; set; }
    public List<Producto> Productos { get; set; }
    public string MetodoPago { get; set; }

    public Venta(Cliente cliente, List<Producto> productos, string metodoPago)
    {
        Cliente = cliente;
        Productos = productos;
        MetodoPago = metodoPago;
    }

    public void MostrarDetalleVenta()
    {
        Console.WriteLine($"Cliente: {Cliente.Nombre}");
        Console.WriteLine($"Dirección: {Cliente.Direccion}");
        Console.WriteLine($"Teléfono: {Cliente.Telefono}");
        Console.WriteLine($"Email: {Cliente.Email}");
        Console.WriteLine($"Método de Pago: {MetodoPago}");
        Console.WriteLine("Productos Comprados:");

        decimal total = 0;

        foreach (var producto in Productos)
        {
            Console.WriteLine($"- {producto.Nombre} ({producto.Marca}) - {producto.Unidad} - RD${producto.PrecioUnitario}");
            total += producto.PrecioUnitario;
        }

        Console.WriteLine($"Total a Pagar: RD${total}");
    }
}
