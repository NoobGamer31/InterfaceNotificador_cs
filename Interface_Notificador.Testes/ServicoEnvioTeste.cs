// Certifique-se de que os namespaces estão corretos!
using Moq;
using Interface_Notificador; // Nome do seu projeto principal
using Xunit;

public class ServicoEnvioTests
{
    // Verifica se o ServicoEnvio chama a dependência (o Notificador FALSO)
    [Fact]
    public void Enviar_ChamadoComSucesso_DeveChamarMetodoEnviarDoNotificador()
    {
        // 1. ARRANGE: Prepara o MOCK (Imitação do INotificador)
        var notificadorMock = new Mock<INotificador>();

        // SUT (System Under Test): Injete o MOCK no seu ServicoEnvio
        var sut = new ServicoEnvio(notificadorMock.Object);

        string destinatarioTeste = "teste@exemplo.com";
        string mensagemTeste = "Mensagem de teste.";

        // 2. ACT: Executa o método que queremos testar
        sut.Enviar(destinatarioTeste, mensagemTeste);

        // 3. ASSERT: Verifica se o MOCK foi chamado *exatamente* uma vez com os argumentos corretos
        notificadorMock.Verify(
            n => n.Enviar(destinatarioTeste, mensagemTeste),
            Times.Once()
        );
    }
}