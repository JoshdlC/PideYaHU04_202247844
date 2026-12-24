using PideYa.Models;

namespace PideYa.Services;

public interface IProductoService
{
    List<Producto> ObtenerTodos();
    List<Producto> ObtenerActivos();
    void CambiarEstado(int id);
}

public class ProductoService : IProductoService
{
    private readonly List<Producto> _productos =
    [
        new() { Id = 1, Nombre = "Café Americano", Precio = 15.00m, Disponible = true },
        new() { Id = 2, Nombre = "Sandwich de Pollo", Precio = 28.00m, Disponible = true },
        new() { Id = 3, Nombre = "Panini Caprese", Precio = 32.00m, Disponible = false },
        new() { Id = 4, Nombre = "Jugo de Naranja", Precio = 12.00m, Disponible = true }
    ];

    public List<Producto> ObtenerTodos() => _productos;

    public List<Producto> ObtenerActivos() =>
        _productos.Where(p => p.Disponible).ToList();

    public void CambiarEstado(int id)
    {
        var producto = _productos.FirstOrDefault(p => p.Id == id);
        if (producto is not null)
        {
            producto.Disponible = !producto.Disponible;
        }
    }
}