using AppBlazor.Entities;

namespace AppBlazor.Client.Services
{
    public class LibroService
    {
        private List<LibroFormCLS> libros;
        private TipoLibroService tipolibroservice;
        public LibroService(TipoLibroService librotipo)
        {
            tipolibroservice = librotipo;
            libros = new List<LibroFormCLS>();
            libros.Add(new LibroFormCLS { IdLibro = 1, Titulo = "Cien años de soledad", Descripcion = "Novela del escritor colombiano Gabriel García Márquez, publicada en 1967. Es una de las obras más importantes de la literatura hispanoamericana y universal.", NombreTipoLibro = "Cuento" });
            libros.Add(new LibroFormCLS { IdLibro = 2, Titulo = "Don Quijote de la Mancha", Descripcion = "Novela escrita por Miguel de Cervantes Saavedra, publicada en dos partes en 1605 y 1615. Es considerada la primera novela moderna y una de las más importantes de la literatura española.", NombreTipoLibro="Novela" });
            libros.Add(new LibroFormCLS { IdLibro = 3, Titulo = "La sombra del viento", Descripcion = "Novela del escritor español Carlos Ruiz Zafón, publicada en 2001. Es la primera entrega de la serie 'El Cementerio de los Libros Olvidados' y ha sido traducida a numerosos idiomas.", NombreTipoLibro = "Cuento" });

        }
        public List<LibroFormCLS> GetLibros()
        {
            return libros;
        }
        public void DeleteLibro(int id)
        {
            var libro = libros.FirstOrDefault(l => l.IdLibro == id);
            if (libro != null)
            {
                libros.Remove(libro);
            }
        }
        public LibroFormCLS findLibro(int idlibro1)
        {
            var obj = libros.FirstOrDefault(l => l.IdLibro == idlibro1);
            if (obj != null)
            {
                obj.idtipoLibro = tipolibroservice.obtenerTipoLibro(obj.NombreTipoLibro);
                return obj;
                
            }
            else
            {
                return new LibroFormCLS();
            }
        }
        public void SaveLibro(LibroFormCLS libro, bool esEdicion= false)
        {
            if (!esEdicion)
            {
                libros.Add(libro);
            }
            else
            {
                var existingLibro = libros.FirstOrDefault(l => l.IdLibro == libro.IdLibro);
                if (existingLibro != null)
                {
                    existingLibro.Titulo = libro.Titulo;
                    existingLibro.Descripcion = libro.Descripcion;
                    existingLibro.NombreTipoLibro = libro.NombreTipoLibro;
                }
            }
        }
    }
}
