using System.Text.Json;
using ConsumoAPI.Models;
using ConsumoAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConsumoAPI.Controllers;

public class ItemController(IItemService itemService) : Controller
{
    public async Task<IActionResult> Index(int? id)
    {
        if (id.HasValue)
        {
            var resposta = await itemService.ObterItemId(id.Value);

            if (resposta.Data != null)
            {
                return View(new List<Item> { resposta.Data });
            }

            ViewBag.Mensagem = resposta.Error ?? "Item não encontrado.";
            return View(new List<Item>());
        }

        var todos = await itemService.ObterTodosItensAsync();
        return View(todos.Data);
    }

    
    

    
    public IActionResult Create()
    {
        return View(new Item());
    }

    [HttpPost]
    public async Task<IActionResult> Create(Item item)
    {
        var resposta = await itemService.CriarItemAsync(item);
        if (resposta.Error == null) return RedirectToAction("Index");
        return View(item);
    }
    
    public async Task<IActionResult> Edit(int id)
    {
        var resposta = await itemService.ObterTodosItensAsync();
        var item = resposta.Data.FirstOrDefault(i => i.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }
    
    [HttpPost]
    public async Task<IActionResult> Edit(int id, Item item)
    {
        var resposta = await itemService.AtualizarItemAsync(id, item);
        if (resposta.Error == null) return RedirectToAction("Index");
        return View(item);
    }
    
    public async Task<IActionResult> Delete(int id)
    {
        var resposta = await itemService.ObterTodosItensAsync();
        var item = resposta.Data.FirstOrDefault(i => i.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }
    
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var resposta = await itemService.DeletarItemAsync(id);
        if (resposta.Data) return RedirectToAction("Index");
        return View();
    }
}