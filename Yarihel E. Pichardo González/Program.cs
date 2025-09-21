using System;
using System.Collections.Generic;

namespace Yarihel_E.Pichardo_González
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.Title = "Sistema de Ventas";

            // Crear clientes
            var cliente1 = new Cliente("Carlos Pérez", "Av. Independencia #101, Santo Domingo", "809-555-1234", "carlos@gmail.com");
            var cliente2 = new Cliente("Ana Gómez", "Calle Sol #45, Santiago", "829-777-5678", "ana@hotmail.com");

            // Crear productos
            var producto1 = new Producto("Aceite de Maíz", "Crisol", "Galón", 400m);
            var producto2 = new Producto("Pasta Dental", "Colgate", "Tubo 100ml", 120m);
            var producto3 = new Producto("Sopita de Pollo", "Maggi", "Unidad", 15m);

            // Crear ventas
            var venta1 = new Venta(cliente1, new List<Producto> { producto1, producto3 }, "Efectivo");
            var venta2 = new Venta(cliente2, new List<Producto> { producto2 }, "Tarjeta de Crédito");

            // Mostrar detalles de las ventas
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("--- Venta 1 ---");
            Console.ResetColor();
            venta1.MostrarDetalleVenta();

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("--- Venta 2 ---");
            Console.ResetColor();
            venta2.MostrarDetalleVenta();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ResetColor();
            Console.ReadKey();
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

    public class Producto
    {
        public string Nombre { get; set; }
        public string Marca { get; set; }
        public string Presentacion { get; set; }
        public decimal Precio { get; set; }

        public Producto(string nombre, string marca, string presentacion, decimal precio)
        {
            Nombre = nombre;
            Marca = marca;
            Presentacion = presentacion;
            Precio = precio;
        }
    }

    public class Venta
    {
        public Cliente Cliente { get; set; }
        public List<Producto> Productos { get; set; }
        public string MetodoPago { get; set; }
        public decimal Total { get; set; }

        public Venta(Cliente cliente, List<Producto> productos, string metodoPago)
        {
            Cliente = cliente;
            Productos = productos;
            MetodoPago = metodoPago;
            CalcularTotal();
        }

        private void CalcularTotal()
        {
            foreach (var producto in Productos)
            {
                Total += producto.Precio;
            }
        }

        public void MostrarDetalleVenta()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Cliente: {Cliente.Nombre}");
            Console.ResetColor();
            Console.WriteLine($"Dirección: {Cliente.Direccion}");
            Console.WriteLine($"Teléfono: {Cliente.Telefono}");
            Console.WriteLine($"Email: {Cliente.Email}");
            Console.WriteLine($"Método de Pago: {MetodoPago}");
            Console.WriteLine("Productos:");
            foreach (var producto in Productos)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"- {producto.Nombre} ({producto.Marca}, {producto.Presentacion}) - RD${producto.Precio}");
                Console.ResetColor();
            }
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Total a pagar: RD${Total}");
            Console.ResetColor();
        }
    }
}
