using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

// No transporte STDIO, o stdout é reservado para o protocolo MCP.
// Por isso mandamos TODOS os logs para o stderr — senão eles corrompem
// a comunicação com o cliente.
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

// Registra o servidor MCP, usa transporte por entrada/saída padrão (STDIO)
// e varre o assembly procurando classes marcadas como ferramentas.
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();