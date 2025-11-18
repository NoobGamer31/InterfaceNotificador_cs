using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Notificador
{
    internal class NotificadorEmail : INotificador
    {
        public void Enviar(string destinatario, string mensagem)
        {
            Console.WriteLine($"A mensagem: \" {mensagem} \" foi enviada para {destinatario} (Via EMAIL)");
        }
    }
}
