using System.Text;
using System.Text.Json;
using ConsumoAPI.Models;

namespace ConsumoAPI.Services;

public class ItemService(HttpClient httpClient) : IItemService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private const string BaseUrl = "http://localhost:3000/items";
    
    public async Task<ApiResponse<List<Item>>> ObterTodosItensAsync()
    {
        var resposta = await httpClient.GetAsync(BaseUrl);
        var conteudo = await resposta.Content.ReadAsStringAsync();
        var itens = JsonSerializer.Deserialize<List<Item>>(conteudo, JsonOptions);
        return new ApiResponse<List<Item>> { Data = itens ?? [] };
    }

    public async Task<ApiResponse<Item>> ObterItemId(int id)
    {
        var resposta = await httpClient.GetAsync($"{BaseUrl}/{id}");
        if (!resposta.IsSuccessStatusCode)
        {
            return new ApiResponse<Item> { Error = $"Item com ID {id} não encontrado" };
        }

        var conteudo = await resposta.Content.ReadAsStringAsync();
        var item = JsonSerializer.Deserialize<Item>(conteudo, JsonOptions);
        return new ApiResponse<Item> { Data = item };
    }


    public async Task<ApiResponse<Item>> CriarItemAsync(Item item)
    {
        var json = JsonSerializer.Serialize(new { name = item.Name });
        var conteudo = new StringContent(json, Encoding.UTF8, "application/json");
        var resposta = await httpClient.PostAsync(BaseUrl, conteudo);

        var conteudoResposta = await resposta.Content.ReadAsStringAsync();
        var novoItem = JsonSerializer.Deserialize<Item>(conteudoResposta, JsonOptions);
        return new ApiResponse<Item> { Data = novoItem };
    }
    
    public async Task<ApiResponse<Item>> AtualizarItemAsync(int id, Item item)
    {
        var json = JsonSerializer.Serialize(new { name = item.Name });
        var conteudo = new StringContent(json, Encoding.UTF8, "application/json");
        var resposta = await httpClient.PutAsync($"{BaseUrl}/{id}", conteudo);

        if (!resposta.IsSuccessStatusCode)
        {
            return new ApiResponse<Item> { Error = $"Erro ao atualizar item {id}" };
        }

        var conteudoResposta = await resposta.Content.ReadAsStringAsync();
        var itemAtualizado = JsonSerializer.Deserialize<Item>(conteudoResposta, JsonOptions);
        return new ApiResponse<Item> { Data = itemAtualizado };
    }
    
    public async Task<ApiResponse<bool>> DeletarItemAsync(int id)
    {
        var resposta = await httpClient.DeleteAsync($"{BaseUrl}/{id}");

        if (!resposta.IsSuccessStatusCode)
        {
            return new ApiResponse<bool> { Data = false, Error = $"Erro ao excluir item {id}" };
        }

        return new ApiResponse<bool> { Data = true };
    }
}
