using System;
using System.Collections.Generic;
using System.Text;

namespace Practica_1
{
    internal class OCP
    {
        public interface IDescuento
        {
            double Aplicar(double monto);
        }

        public class ClienteRegular : IDescuento
        {
            public double Aplicar(double monto) => monto * 0.9;
        }

        public class ClienteVIP : IDescuento
        {
            public double Aplicar(double monto) => monto * 0.8;
        }

        public class CalculadoraDeDescuentos
        {
            public double Calcular(IDescuento descuento, double monto)
            {
                return descuento.Aplicar(monto);
            }
        }
    }
}
