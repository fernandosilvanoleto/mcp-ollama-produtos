# Chat com IA Local + MCP + API Externa (.NET 10 + Ollama)

Projeto que integra um modelo de IA rodando localmente (via **Ollama**) a uma
**API externa**, usando o **Model Context Protocol (MCP)** como ponte. O usuário
conversa por um chat de console; quando a pergunta envolve produtos, o modelo
decide **sozinho** chamar uma ferramenta MCP, que consulta a API externa e
devolve os dados reais para o usuário.

## Fluxo


Usuário → Chat (console) → Modelo de IA (llama3.2 via Ollama)
        → Servidor MCP (.NET 10) → API externa (Fake Store API)
        → resposta volta para o usuário

## Arquitetura

O projeto tem dois aplicativos .NET 10:

- **ProdutosMcpServer** — servidor MCP que expõe duas ferramentas (*tools*) e as
  disponibiliza via transporte STDIO:
  - `listar_produtos` — lista os produtos da loja (id, título, preço, categoria).
  - `buscar_produto_por_id` — retorna os detalhes de um produto pelo id.

  As ferramentas consultam a **Fake Store API** (`https://fakestoreapi.com`),
  uma API pública e gratuita, sem necessidade de chave.

- **ChatClient** — cliente de chat no console. Ele sobe o servidor MCP como
  subprocesso, descobre as ferramentas disponíveis, conversa com o Ollama e
  deixa o modelo invocar as ferramentas automaticamente quando necessário.

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Ollama](https://ollama.com/download) instalado e em execução
- Modelo **llama3.2** baixado:
  
  Comando em powershell: ollama pull llama3.2
  ```
- (Opcional) [Node.js](https://nodejs.org) — apenas se quiser testar o servidor
  isoladamente com o MCP Inspector.

## Como rodar

1. Confirme que o Ollama está em execução:
   powershell - { curl ou Invoke-RestMethod }.exe http://localhost:11434   ```
   Deve responder `Ollama is running`.

2. Execute o cliente de chat (ele sobe o servidor MCP automaticamente):
   
   powershell
   
   cd ChatClient
   
   dotnet run

3. O terminal mostrará as ferramentas encontradas e abrirá o chat.
   Digite suas perguntas. Para encerrar, digite `sair`.

> Observação: não é necessário iniciar o `ProdutosMcpServer` manualmente — o
> `ChatClient` o inicia sozinho via STDIO.

## Exemplos de perguntas

- `Quais produtos estão disponíveis na loja?`
  → o modelo chama `listar_produtos` e responde com o catálogo real.
- `Me dê os detalhes do produto de id 1`
  → o modelo chama `buscar_produto_por_id`.
- `Olá, tudo bem?`
  → conversa normal, sem chamar nenhuma ferramenta.

## Testar o servidor isoladamente (opcional)

Com o Node.js instalado, é possível inspecionar o servidor MCP sem o cliente:

```powershell
cd ProdutosMcpServer
npx @modelcontextprotocol/inspector dotnet run
```

O MCP Inspector abre no navegador; clique em **Connect**, depois em
**List Tools** e execute cada ferramenta.

## Tecnologias

- .NET 10
- Ollama + llama3.2
- Model Context Protocol (SDK oficial C#: `ModelContextProtocol`)
- OllamaSharp + Microsoft.Extensions.AI (integração e invocação de ferramentas)
- Fake Store API (fonte de dados externa)