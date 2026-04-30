using System;
using System.Collections.Generic;
using System.Text;

namespace Practica_1
{
    internal class LSP
    {
        public abstract class Vehiculo
        {
            public abstract void Encender();
        }

        public interface IVehiculoConMaletero
        {
            void AbrirMaletero();
        }

        public class Coche : Vehiculo, IVehiculoConMaletero
        {
            public override void Encender()
            {
                Console.WriteLine("El coche se ha encendido.");
            }
            public void AbrirMaletero()
            {
                Console.WriteLine("El maletero del coche se ha abierto.");
            }
        }

        public class Bicicleta : Vehiculo
        {
            public override void Encender()
            {
                Console.WriteLine("La bicicleta no necesita ser encendida.");
            }
        }
    }
}
