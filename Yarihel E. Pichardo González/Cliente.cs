using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yarihel_E.Pichardo_González
{
    internal class Cliente
    {
    }
}
public class Cliente
{
    public string Nombre { get; set; }
    public string Direccion { get; set; }
    public string Telefono { get; set; }
    public string Email { get; set; }

    public Cliente(string nombre, string direccion, string telefono, string email)
    {
        Nombre = nombre;
        Direccion = direccion;
        Telefono = telefono;
        Email = email;
    }
}
