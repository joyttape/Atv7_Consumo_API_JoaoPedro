using ConsumoAPI.Models;

namespace ConsumoAPI.Services;

public interface IItemService
{
    Task<ApiResponse<List<Item>>> ObterTodosItensAsync();
    
    Task<ApiResponse<Item>> ObterItemId(int id);
    Task<ApiResponse<Item>> CriarItemAsync(Item item);
    Task<ApiResponse<Item>> AtualizarItemAsync(int id, Item item);
    Task<ApiResponse<bool>> DeletarItemAsync(int id);
}