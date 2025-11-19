using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Notificador
{
    public class NotificadorEmail : INotificador
    {
        // Copia exatamente a base, mas ele próprio tem o jeito de fazer
        public void Enviar(string destinatario, string mensagem)
        {
            Console.WriteLine($"A mensagem: \" {mensagem} \" foi enviada para {destinatario} (Via EMAIL)");
        }

        // Nunca pode ser public, para adicionar privates, a lógica, deve-se não prometer no contrato de interface
    }
}
