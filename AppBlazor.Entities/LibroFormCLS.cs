using System.ComponentModel.DataAnnotations;

namespace AppBlazor.Entities
{
    public class LibroFormCLS
    {
        [Required (ErrorMessage = "El id del libro es requerido")]
        [Range(0, int.MaxValue, ErrorMessage = "Id debe ser positivo")]
        public int IdLibro { get; set; }
        [Required (ErrorMessage = "El titulo es requerido")]
        [MaxLength (50, ErrorMessage = "Longitud maxima es de 100 caracteres")]
        public string Titulo { get; set; } = null!;
        [Required (ErrorMessage = "El resumen es requerido")]
        [MinLength (20, ErrorMessage = "Longitud minima es de 20 caracteres")]
        public string Descripcion { get; set; } = null!;
        [Required(ErrorMessage = "El Tipo de libro es requerido")]
        public string NombreTipoLibro { get; set; }= null!;
        [Required(ErrorMessage = "El id del libro es requerido")]
        [Range(0, int.MaxValue, ErrorMessage = "Id debe ser positivo")]
        public int idtipoLibro { get; set; }



    }
}
