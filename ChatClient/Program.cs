using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using OllamaSharp;
using System;
using System.IO;

// ------------------------------------------------------------------
// 1. Configuração do Ollama (modelo local)
// ------------------------------------------------------------------
var ollamaEndpoint = new Uri("http://localhost:11434");
var modelo = "llama3.2";

// ------------------------------------------------------------------
// 2. Sobe o servidor MCP como subprocesso e conecta nele (via STDIO).
//    O caminho aponta para o .csproj do servidor; "dotnet run" o executa.
// ------------------------------------------------------------------
Console.WriteLine("Iniciando o servidor MCP e conectando...");

var caminhoServidor = Path.GetFullPath(Path.Combine(
    AppContext.BaseDirectory,
    "..", "..", "..", "..",
    "ProdutosMcpServer", "ProdutosMcpServer.csproj"));

Console.WriteLine($"Servidor MCP: {caminhoServidor}");
if (!File.Exists(caminhoServidor))
{
    Console.WriteLine("ERRO: não encontrei o .csproj do servidor nesse caminho.");
    return;
}

var transporte = new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "ProdutosMcpServer",
    Command = "dotnet",
    Arguments = ["run", "--project", caminhoServidor]
});

await using var mcpClient = await McpClient.CreateAsync(transporte);

// Descobre as ferramentas expostas pelo servidor.
var ferramentas = await mcpClient.ListToolsAsync();

Console.WriteLine($"Conectado. Ferramentas disponíveis ({ferramentas.Count}):");
foreach (var t in ferramentas)
    Console.WriteLine($"  - {t.Name}: {t.Description}");
Console.WriteLine();

// ------------------------------------------------------------------
// 3. Cliente de chat do Ollama, com invocação automática de ferramentas.
//    O UseFunctionInvocation() faz TODO o loop de tool calling por nós.
// ------------------------------------------------------------------
IChatClient chatClient = new ChatClientBuilder(
        new OllamaApiClient(ollamaEndpoint, modelo))
    .UseFunctionInvocation()
    .Build();

// ------------------------------------------------------------------
// 4. Histórico da conversa. O system prompt orienta o modelo a usar
//    as ferramentas quando a pergunta for sobre produtos.
// ------------------------------------------------------------------
var mensagens = new List<ChatMessage>
{
    new(ChatRole.System,
        "Você é um assistente de uma loja. Quando o usuário perguntar sobre " +
        "produtos, catálogo ou preços, use as ferramentas disponíveis para " +
        "buscar os dados reais antes de responder. Responda sempre em português.")
};

// Opções do chat: passamos as ferramentas do MCP para o modelo.
var opcoes = new ChatOptions
{
    Tools = [.. ferramentas]
};

Console.WriteLine("Chat pronto! Digite sua mensagem (ou 'sair' para encerrar).");
Console.WriteLine(new string('-', 60));

// ------------------------------------------------------------------
// 5. Loop de chat
// ------------------------------------------------------------------
while (true)
{
    Console.Write("\nVocê: ");
    var entrada = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(entrada)) continue;
    if (entrada.Trim().Equals("sair", StringComparison.OrdinalIgnoreCase)) break;

    mensagens.Add(new ChatMessage(ChatRole.User, entrada));

    Console.Write("IA: ");
    var resposta = "";

    // Resposta em streaming (aparece token a token).
    await foreach (var update in chatClient.GetStreamingResponseAsync(mensagens, opcoes))
    {
        Console.Write(update.Text);
        resposta += update.Text;
    }
    Console.WriteLine();

    // Guarda a resposta no histórico para manter o contexto.
    mensagens.Add(new ChatMessage(ChatRole.Assistant, resposta));
}

Console.WriteLine("Até logo!");