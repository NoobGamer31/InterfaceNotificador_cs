using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Notificador
{
    public interface INotificador
    {
        // Ditar o que todo o notificador deve ter:
        void Enviar(string destinatario, string mensagem);
    }
}
