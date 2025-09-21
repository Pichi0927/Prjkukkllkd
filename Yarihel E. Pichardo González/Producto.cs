using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yarihel_E.Pichardo_González
{
    internal class Producto
    {
    }
}


public class Producto
{
    public string Nombre { get; set; }
    public string Marca { get; set; }
    public string Unidad { get; set; }
    public decimal PrecioUnitario { get; set; }

    public Producto(string nombre, string marca, string unidad, decimal precioUnitario)
    {
        Nombre = nombre;
        Marca = marca;
        Unidad = unidad;
        PrecioUnitario = precioUnitario;
    }
}
