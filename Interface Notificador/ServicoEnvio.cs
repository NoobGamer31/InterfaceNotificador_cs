using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Notificador
{
    internal class ServicoEnvio
    {
        private readonly INotificador notificador;
        public ServicoEnvio(INotificador notificador)
        {
            this.notificador = notificador;
        }

        public void Enviar(string destinatario, string mensagem)
        {
            Console.WriteLine($"---- LOG {DateTime.Now}");
            notificador.Enviar(destinatario, mensagem);
        }
    }
}
