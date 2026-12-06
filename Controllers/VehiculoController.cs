using DSW1_T2_CANAZAS_ROSAS_WILLIAN_ROY.Data;
using DSW1_T2_CANAZAS_ROSAS_WILLIAN_ROY.Models;
using Microsoft.AspNetCore.Mvc;

namespace DSW1_T2_CANAZAS_ROSAS_WILLIAN_ROY.Controllers;

public sealed class VehiculoController : Controller
{
    private const int TamanoPagina = 8;
    private readonly VehiculoRepository _vehiculoRepository;
    private readonly ILogger<VehiculoController> _logger;

    public VehiculoController(VehiculoRepository vehiculoRepository, ILogger<VehiculoController> logger)
    {
        _vehiculoRepository = vehiculoRepository;
        _logger = logger;
    }

    public IActionResult Index(int pagina = 1)
    {
        ViewBag.Mensaje = TempData["Mensaje"];
        ViewBag.Error = TempData["Error"];

        try
        {
            return View(CrearListado(string.Empty, string.Empty, pagina));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo listar los vehículos.");
            ViewBag.Error ??= "No se pudo conectar con SQL Server. Revise la cadena de conexión y ejecute el script de base de datos.";
            return View(new VehiculoListadoViewModel { PaginaActual = Math.Max(1, pagina), TamanoPagina = TamanoPagina });
        }
    }

    [HttpGet]
    public IActionResult Buscar(string? marca, string? modelo, int pagina = 1)
    {
        var marcaFiltro = marca?.Trim() ?? string.Empty;
        var modeloFiltro = modelo?.Trim() ?? string.Empty;
        if (marcaFiltro.Length == 0 && modeloFiltro.Length == 0)
        {
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Marca = marcaFiltro;
        ViewBag.Modelo = modeloFiltro;
        try
        {
            return View("Index", CrearListado(marcaFiltro, modeloFiltro, pagina));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo buscar vehículos por marca y modelo.");
            ViewBag.Error = "No se pudo realizar la búsqueda. Revise la conexión con SQL Server.";
            return View("Index", new VehiculoListadoViewModel
            {
                Marca = marcaFiltro,
                Modelo = modeloFiltro,
                PaginaActual = Math.Max(1, pagina),
                TamanoPagina = TamanoPagina
            });
        }
    }

    [HttpGet]
    public IActionResult Detalle(int id)
    {
        ViewBag.Mensaje = TempData["Mensaje"];
        ViewBag.Error = TempData["Error"];

        try
        {
            var vehiculo = _vehiculoRepository.ObtenerPorId(id);
            if (vehiculo is null)
            {
                TempData["Error"] = "No se encontró el vehículo solicitado.";
                return RedirectToAction(nameof(Index));
            }

            return View(vehiculo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo cargar el vehículo {Id}.", id);
            TempData["Error"] = "No se pudo cargar el detalle. Revise la conexión con SQL Server.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    public IActionResult Crear() => View(new Vehiculo { Anio = DateTime.Now.Year });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(Vehiculo vehiculo)
    {
        if (!ModelState.IsValid)
        {
            return View(vehiculo);
        }

        try
        {
            var id = _vehiculoRepository.Registrar(vehiculo);
            TempData["Mensaje"] = $"El vehículo se registró correctamente con el código {id}.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo registrar el vehículo.");
            ViewBag.Error = "No se pudo registrar el vehículo. Revise la conexión y los datos ingresados.";
            return View(vehiculo);
        }
    }

    [HttpGet]
    public IActionResult Editar(int id)
    {
        try
        {
            var vehiculo = _vehiculoRepository.ObtenerPorId(id);
            if (vehiculo is null)
            {
                TempData["Error"] = "No se encontró el vehículo solicitado.";
                return RedirectToAction(nameof(Index));
            }

            return View(vehiculo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo cargar el vehículo {Id} para editarlo.", id);
            TempData["Error"] = "No se pudo cargar el vehículo. Revise la conexión con SQL Server.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(int id, Vehiculo vehiculo)
    {
        if (id != vehiculo.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(vehiculo);
        }

        try
        {
            if (!_vehiculoRepository.Actualizar(vehiculo))
            {
                TempData["Error"] = "No se actualizó el vehículo porque ya no existe.";
            }
            else
            {
                TempData["Mensaje"] = "Los datos del vehículo se actualizaron correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo actualizar el vehículo {Id}.", id);
            ViewBag.Error = "No se pudo actualizar el vehículo. Revise la conexión y los datos ingresados.";
            return View(vehiculo);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        try
        {
            if (_vehiculoRepository.Eliminar(id))
            {
                TempData["Mensaje"] = "El vehículo se eliminó correctamente.";
            }
            else
            {
                TempData["Error"] = "No se eliminó el vehículo porque no existe.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo eliminar el vehículo {Id}.", id);
            TempData["Error"] = "No se pudo eliminar el vehículo. Revise si existen registros relacionados.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reservar(int id)
    {
        try
        {
            if (_vehiculoRepository.Reservar(id))
            {
                TempData["Mensaje"] = "La reserva se realizó correctamente.";
            }
            else
            {
                TempData["Error"] = "No se pudo reservar el vehículo. Solo se pueden reservar vehículos disponibles.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo reservar el vehículo {Id}.", id);
            TempData["Error"] = "No se pudo completar la reserva. Revise la conexión con SQL Server.";
        }

        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult FinalizarReserva(int id)
    {
        try
        {
            if (_vehiculoRepository.FinalizarReserva(id))
            {
                TempData["Mensaje"] = "La reserva finalizó y el vehículo volvió a estar disponible.";
            }
            else
            {
                TempData["Error"] = "No se pudo finalizar la reserva porque el vehículo no figura como reservado.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo finalizar la reserva del vehículo {Id}.", id);
            TempData["Error"] = "No se pudo finalizar la reserva. Revise la conexión con SQL Server.";
        }

        return RedirectToAction(nameof(Detalle), new { id });
    }

    private VehiculoListadoViewModel CrearListado(string marca, string modelo, int paginaSolicitada)
    {
        var totalRegistros = _vehiculoRepository.Contar(marca, modelo);
        var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)TamanoPagina);
        var pagina = Math.Clamp(paginaSolicitada, 1, Math.Max(totalPaginas, 1));
        var tieneBusqueda = !string.IsNullOrWhiteSpace(marca) || !string.IsNullOrWhiteSpace(modelo);

        var vehiculos = tieneBusqueda
            ? _vehiculoRepository.BuscarPaginado(marca, modelo, pagina, TamanoPagina)
            : pagina == 1
                ? ListarVehiculos()
                : ListarVehiculos(pagina);

        return new VehiculoListadoViewModel
        {
            Vehiculos = vehiculos.ToList(),
            PaginaActual = pagina,
            TamanoPagina = TamanoPagina,
            TotalPaginas = totalPaginas,
            TotalRegistros = totalRegistros,
            Marca = marca,
            Modelo = modelo
        };
    }

    private IEnumerable<Vehiculo> ListarVehiculos() => _vehiculoRepository.ListarPaginado(1, TamanoPagina);

    private IEnumerable<Vehiculo> ListarVehiculos(int pagina) => _vehiculoRepository.ListarPaginado(pagina, TamanoPagina);
}
