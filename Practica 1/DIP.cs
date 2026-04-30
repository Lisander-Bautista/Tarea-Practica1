using System;
using System.Collections.Generic;
using System.Text;

namespace Practica_1
{
    internal class DIP
    {
        public interface IServicioCorreo
        {
            void Conectar();
            void EnviarCorreo(string destinatario, string mensaje);
        }

        public class SmtpCliente : IServicioCorreo
        {
            public void Conectar()
            {
                Console.WriteLine("Conectando al servidor SMTP...");
            }
            public void EnviarCorreo(string destinatario, string mensaje)
            {
                Console.WriteLine($"Enviando correo a {destinatario} con el mensaje: {mensaje}");
            }
        }

        public class ServicioCorreoApi : IServicioCorreo
        {
            public void Conectar()
            {
                Console.WriteLine("Conectando a la API de correo...");
            }
            public void EnviarCorreo(string destinatario, string mensaje)
            {
                Console.WriteLine($"Enviando correo a {destinatario} con el mensaje: {mensaje} a través de la API");
            }
        }

        public class EnvioDeCorreo
        {
            private readonly IServicioCorreo _servicioCorreo;

            public EnvioDeCorreo(IServicioCorreo servicioCorreo)
            {
                _servicioCorreo = servicioCorreo;
            }

            public void EnviarCorreo(string destinatario, string mensaje)
            {
                _servicioCorreo.Conectar();
                _servicioCorreo.EnviarCorreo(destinatario, mensaje);
            }
        }
    }
}
