using AppBlazor.Entities;
using System.ComponentModel.DataAnnotations;
namespace AppBlazor.test

{
    public class LibroFormCLSTest
    {
        private List<ValidationResult> ValidarModelo(object modelo)
        {
            var resultado = new List<ValidationResult>();
            var contexto = new ValidationContext(modelo, null, null);
            Validator.TryValidateObject(modelo, contexto, resultado, true);
            return resultado;
        }
        [Fact]
        public void ValidacionDebeFallarCuandoCamposEstanVacios()
        {
            var libro = new LibroFormCLS();
            var errores = ValidarModelo(libro);

            Assert.Contains(errores, e => e.ErrorMessage!.Contains("El id del libro es requerido")
            || e.ErrorMessage!.Contains("Id debe ser positivo"));

            Assert.Contains(errores, e => e.ErrorMessage!.Contains("El titulo es requerido"));

            Assert.Contains(errores, e => e.ErrorMessage!.Contains("El resumen es requerid"));

        }
        [Fact]
        public void ValidacionDebePasarconDatosCorrectos()
        {
            var libro = new LibroFormCLS()
            {
                IdLibro = 1,
                Titulo = "Libro de prueba",
                Descripcion = "Este es el resumen del libro de prueba"
            };
            var errores = ValidarModelo(libro);
            Assert.Empty(errores);

        }
    }
}