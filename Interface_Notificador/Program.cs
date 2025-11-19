namespace Interface_Notificador
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ERRO: INotificador notificador = new INotificador();
            INotificador notEmail = new NotificadorEmail();
            INotificador notSMS = new NotificadorSMS();

            ServicoEnvio servicoEnvioEmail = new ServicoEnvio(notEmail);
            ServicoEnvio servicoEnvioSMS = new ServicoEnvio(notSMS);

            // Enviar via servico
            servicoEnvioEmail.Enviar("Gemini", "Acho que fiz bem o exercício!");
            servicoEnvioSMS.Enviar("Cerebro", "Acorde");

            // Enviar via notificador
            notSMS.Enviar("SMS", "SMS enviado");
            notEmail.Enviar("Email", "Email enviado");

            Console.ReadLine();
            
        }
    }
}
