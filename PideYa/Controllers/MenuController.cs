using Microsoft.AspNetCore.Mvc;
using PideYa.Services;

namespace PideYa.Controllers;

public class MenuController : Controller
{
    private readonly IProductoService _productoService;

    public MenuController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var activos = _productoService.ObtenerActivos();
        return View(activos);
    }
}