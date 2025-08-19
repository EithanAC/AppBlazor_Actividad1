using System.ComponentModel.DataAnnotations;

namespace AppBlazor.Entities
{
    public class EmpleadoFormCLS
    {
        [Required(ErrorMessage = "El numero de empleado es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El valor debe ser positivo")]
        public int? num_empl { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        public string? nombre { get; set; } = null;

        [Required(ErrorMessage = "La edad es requerido")]
        [Range(18, int.MaxValue, ErrorMessage = "Debes ser mayor de 18")]
        public int? edad { get; set; }

        [Required(ErrorMessage = "La fecha de contrato es requerido")]
        [DataType(DataType.Date)]
        [Range(typeof(DateTime), "01/01/1900", "2025-8-19", ErrorMessage = "La fecha de contrato es invalida")]
        public DateTime? fecha_contrato { get; set; }

        [Required(ErrorMessage = "El cargo es requerido")]

        public string? cargo { get; set; }
        [Required(ErrorMessage = "La venta es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El valor de la venta debe ser positivo")]

        public int? ventas { get; set; }

        [Required(ErrorMessage = "La cuota es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El valor de la couta debe ser positivo")]
        public int? cuota { get; set; }

    }
}
