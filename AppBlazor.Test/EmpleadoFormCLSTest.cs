using AppBlazor.Entities;
using System.ComponentModel.DataAnnotations;
using Xunit;
namespace AppBlazor.Test
{
    public class EmpleadoFormCLSTest
    {
        private List<ValidationResult> ValidarModelo(object modelo)
        {
            var resultados = new List<ValidationResult>();
            var contexto = new ValidationContext(modelo, null, null);
            Validator.TryValidateObject(modelo, contexto, resultados, true);
            return resultados;
        }

        [Fact]
        public void ValidacionCampoEstanVacios()
        {
            var empleado = new EmpleadoFormCLS();
            var errores = ValidarModelo(empleado);

            Assert.Contains(errores, e => e.ErrorMessage!.Contains("El numero de empleado es requerido") || e.ErrorMessage!.Contains("El valor debe ser positivo"));
            Assert.Contains(errores, e => e.ErrorMessage!.Contains("El nombre es requerido"));
            Assert.Contains(errores, e => e.ErrorMessage!.Contains("La edad es requerido") || e.ErrorMessage!.Contains("Debe ser mayor de 18"));
            Assert.Contains(errores, e => e.ErrorMessage!.Contains("La fecha de contrato es requerido") || e.ErrorMessage!.Contains("La fecha de contrato es invalida"));
            Assert.Contains(errores, e => e.ErrorMessage!.Contains("El cargo es requerido"));
            Assert.Contains(errores, e => e.ErrorMessage!.Contains("La venta es requerido") || e.ErrorMessage!.Contains("El valor de la venta debe ser positivo"));
            Assert.Contains(errores, e => e.ErrorMessage!.Contains("La cuota es requerido") || e.ErrorMessage!.Contains("El valor de la cuota debe ser positivo"));
        }

        [Fact]
        public void ValidacionDatosCorrectos()
        {
            var empleado = new EmpleadoFormCLS
            {
                num_empl = 12,
                nombre = "Josu",
                edad = 19,
                fecha_contrato = DateTime.Parse("15-05-2025"),
                cargo = "Gerente",
                ventas = 70,
                cuota = 1200
            };
            var errores = ValidarModelo(empleado);
            Assert.Empty(errores);
        }
    }
}
