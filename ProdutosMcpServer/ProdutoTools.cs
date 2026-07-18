using System.ComponentModel;
using System.Text;
using System.Text.Json;
using ModelContextProtocol.Server;

// [McpServerToolType] marca esta classe como um "conjunto de ferramentas"
// que o servidor deve expor ao modelo de IA.
[McpServerToolType]
public static class ProdutoTools
{
    // Um único HttpClient reutilizado para chamar a API externa.
    private static readonly HttpClient _http = new();

    // Cada método com [McpServerTool] vira uma ferramenta que o modelo pode chamar.
    // A Description é o que o modelo lê para decidir QUANDO usar a ferramenta.
    [McpServerTool, Description(
        "Lista os produtos disponíveis na loja (id, título, preço e categoria). " +
        "Use quando o usuário perguntar sobre produtos, catálogo, ou o que está à venda.")]
    public static async Task<string> ListarProdutos()
    {
        var json = await _http.GetStringAsync("https://fakestoreapi.com/products");

        // A API devolve muitos campos; resumimos para o essencial,
        // o que deixa a resposta mais leve para o modelo processar.
        using var doc = JsonDocument.Parse(json);
        var sb = new StringBuilder();
        foreach (var p in doc.RootElement.EnumerateArray())
        {
            var id = p.GetProperty("id").GetInt32();
            var titulo = p.GetProperty("title").GetString();
            var preco = p.GetProperty("price").GetDouble();
            var categoria = p.GetProperty("category").GetString();
            sb.AppendLine($"#{id} | {titulo} | preço: {preco} | categoria: {categoria}");
        }
        return sb.ToString();
    }

    [McpServerTool, Description(
        "Busca um produto específico pelo seu id e retorna os detalhes completos. " +
        "Use quando o usuário pedir informações de um produto por número/id.")]
    public static async Task<string> BuscarProdutoPorId(
        [Description("O id numérico do produto, por exemplo 1")] int id)
    {
        return await _http.GetStringAsync($"https://fakestoreapi.com/products/{id}");
    }
}