using Microsoft.AspNetCore.Mvc;
using NerdStore.Catalogo.Application.DTOs;
using NerdStore.Catalogo.Application.Services;

namespace NerdStore.WebApp.MVC.Controllers.Admin;

public class AdminProdutosController : Controller
{
    private readonly IProdutoAppService _produtoAppService;

    public AdminProdutosController(IProdutoAppService produtoAppService)
    {
        _produtoAppService = produtoAppService;
    }

    [HttpGet]
    [Route("admin-produtos")]
    public async Task<IActionResult> Index()
    {
        return View(await _produtoAppService.ObterTodos());
    }

    [HttpGet]
    [Route("novo-produto")]
    public async Task<IActionResult> NovoProduto()
    {
        return View(await PopularCategorias(new ProdutoDTO()));
    }

    [HttpPost]
    [Route("novo-produto")]
    public async Task<IActionResult> NovoProduto(ProdutoDTO produtoDTO)
    {
        if (!ModelState.IsValid) return View(await PopularCategorias(produtoDTO));

        await _produtoAppService.AtualizarProduto(produtoDTO);

        return RedirectToAction("Index");
    }

    [HttpGet]
    [Route("editar-produto")]
    public async Task<IActionResult> AtualizarProduto(Guid id)
    {
        return View(await PopularCategorias(await _produtoAppService.ObterPorId(id)));
    }

    [HttpPost]
    [Route("editar-produto")]
    public async Task<IActionResult> AtualizarProduto(Guid id, ProdutoDTO ProdutoDTO)
    {
        var produto = await _produtoAppService.ObterPorId(id);
        ProdutoDTO.QuantidadeEstoque = produto.QuantidadeEstoque;

        ModelState.Remove("QuantidadeEstoque");
        if (!ModelState.IsValid) return View(await PopularCategorias(ProdutoDTO));

        await _produtoAppService.AtualizarProduto(ProdutoDTO);

        return RedirectToAction("Index");
    }

    [HttpGet]
    [Route("produtos-atualizar-estoque")]
    public async Task<IActionResult> AtualizarEstoque(Guid id)
    {
        return View("Estoque", await _produtoAppService.ObterPorId(id));
    }

    [HttpPost]
    [Route("produtos-atualizar-estoque")]
    public async Task<IActionResult> AtualizarEstoque(Guid id, int quantidade)
    {
        if(quantidade > 0)
        {
            await _produtoAppService.ReporEstoque(id, quantidade);
        }
        else
        {
            await _produtoAppService.DebitarEstoque(id, quantidade);
        }

        return RedirectToAction("Index");
    }

    private async Task<ProdutoDTO> PopularCategorias(ProdutoDTO produtoDTO)
    {
        produtoDTO.Categorias = await _produtoAppService.ObterCategorias();
        return produtoDTO;
    }
}
