using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Notificador
{
    internal class NotificadorSMS : INotificador
    {
        public void Enviar(string destinatario, string mensagem)
        {
            Console.WriteLine($"{destinatario} recebeu \" {mensagem} \" via SMS");
        }
    }
}
