using System.ComponentModel.DataAnnotations;

namespace DSW1_T2_CANAZAS_ROSAS_WILLIAN_ROY.Models;

public sealed class Vehiculo
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingrese la placa.")]
    [StringLength(10, ErrorMessage = "La placa no puede superar los 10 caracteres.")]
    [Display(Name = "Placa")]
    public string Placa { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese la marca.")]
    [StringLength(60, ErrorMessage = "La marca no puede superar los 60 caracteres.")]
    [Display(Name = "Marca")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el modelo.")]
    [StringLength(60, ErrorMessage = "El modelo no puede superar los 60 caracteres.")]
    [Display(Name = "Modelo")]
    public string Modelo { get; set; } = string.Empty;

    [CustomValidation(typeof(Vehiculo), nameof(ValidarAnio))]
    [Display(Name = "Año")]
    public int Anio { get; set; }

    [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "El precio debe ser mayor que cero.")]
    [Display(Name = "Precio")]
    public decimal Precio { get; set; }

    [Required(ErrorMessage = "Seleccione el estado.")]
    [RegularExpression("^(Disponible|Reservado|Mantenimiento)$", ErrorMessage = "Seleccione Disponible, Reservado o Mantenimiento.")]
    [StringLength(20)]
    [Display(Name = "Estado")]
    public string Estado { get; set; } = "Disponible";

    public static ValidationResult? ValidarAnio(object? value, ValidationContext context)
    {
        if (value is not int anio)
        {
            return new ValidationResult("Ingrese un año válido.");
        }

        var anioMaximo = DateTime.Now.Year + 1;
        return anio is >= 1886 && anio <= anioMaximo
            ? ValidationResult.Success
            : new ValidationResult($"Ingrese un año entre 1886 y {anioMaximo}.");
    }
}
