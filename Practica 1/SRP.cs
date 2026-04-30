using System;
using System.Collections.Generic;
using System.Text;

namespace Practica_1
{
    internal class SRP
    {
        // Clase para crear un pedido
        public class Pedido
        {
            public void CrearPedido(string cliente, string producto)
            {
                Console.WriteLine($"Pedido creado para el cliente {cliente} con el producto {producto}.");
            }
        }

        // Clase para enviar el pedido
        public class EnvioPedido
        {
            public void Envio(string cliente, string direccion)
            {
                Console.WriteLine($"Pedido enviado a la direccion {direccion} para el cliente {cliente}.");
            }

        }

        // Clase para imprimir la factura
        public class Factura
        {
            public void ImprimirFactura(string cliente, string producto)
            {
                Console.WriteLine($"Factura impresa para el cliente {cliente} con el producto {producto}.");
            }
        }

    }
}
