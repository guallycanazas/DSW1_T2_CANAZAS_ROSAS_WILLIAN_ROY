namespace DSW1_T2_CANAZAS_ROSAS_WILLIAN_ROY.Models;

public sealed class VehiculoListadoViewModel
{
    public IReadOnlyList<Vehiculo> Vehiculos { get; init; } = Array.Empty<Vehiculo>();
    public int PaginaActual { get; init; } = 1;
    public int TamanoPagina { get; init; }
    public int TotalPaginas { get; init; }
    public int TotalRegistros { get; init; }
    public string Marca { get; init; } = string.Empty;
    public string Modelo { get; init; } = string.Empty;

    public bool TieneBusqueda => !string.IsNullOrWhiteSpace(Marca) || !string.IsNullOrWhiteSpace(Modelo);
}
