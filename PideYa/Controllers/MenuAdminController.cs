using Microsoft.AspNetCore.Mvc;
using PideYa.Services;

namespace PideYa.Controllers;

public class MenuAdminController : Controller
{
    private readonly IProductoService _productoService;

    public MenuAdminController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var productos = _productoService.ObtenerTodos();
        return View(productos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id)
    {
        _productoService.CambiarEstado(id);
        return RedirectToAction(nameof(Index));
    }
}