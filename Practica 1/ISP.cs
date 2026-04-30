using System;
using System.Collections.Generic;
using System.Text;

namespace Practica_1
{
    internal interface ISP
    {
        public interface ITrabajable
        {
            void Trabajar();
        }

        public interface IComestible
        {
            void Comer();
        }

        public interface IDescansable
        {
            void Descansar();
        }

        public class Humano : ITrabajable, IComestible, IDescansable
        {
            public void Trabajar()
            {
                Console.WriteLine("El humano está trabajando.");
            }
            public void Comer()
            {
                Console.WriteLine("El humano está comiendo.");
            }
            public void Descansar()
            {
                Console.WriteLine("El humano está descansando.");
            }
        }

        public class Robot : ITrabajable
        {
            public void Trabajar()
            {
                Console.WriteLine("El robot está trabajando.");
            }
        }
    }
}
