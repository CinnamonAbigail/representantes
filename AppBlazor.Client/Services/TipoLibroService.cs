using AppBlazor.Entities;
using System.Security.Cryptography.X509Certificates;

namespace AppBlazor.Client.Services
{
    public class TipoLibroService
    {
        private List<TipoLibroCLS> lista;
        public TipoLibroService()
        {
            lista= new List<TipoLibroCLS>()
            {
                new TipoLibroCLS(){idtipolibro=1,nombretipolibro="Ciencia Ficcion"},
                new TipoLibroCLS(){idtipolibro=2,nombretipolibro="Terror"},
                new TipoLibroCLS(){idtipolibro=3,nombretipolibro="Romance"},
                new TipoLibroCLS(){idtipolibro=4,nombretipolibro="Aventura"},
                new TipoLibroCLS(){idtipolibro=5,nombretipolibro="Historia"},
                new TipoLibroCLS(){idtipolibro=6,nombretipolibro="Infantil"},
                new TipoLibroCLS(){idtipolibro=7,nombretipolibro="Fantasia"},
                new TipoLibroCLS(){idtipolibro=8,nombretipolibro="Biografia"},
                new TipoLibroCLS(){idtipolibro=9,nombretipolibro="Cuento"},
                new TipoLibroCLS(){idtipolibro=10,nombretipolibro="Novela"}
            };
          

        }
        public List<TipoLibroCLS> ListarTipoLibro()
        {
            return lista;
        }
        public int obtenerTipoLibro(string nombre)
        {
            var obj = lista.FirstOrDefault(t => t.nombretipolibro == nombre);
            if (obj != null)
            {
                return obj.idtipolibro;
            }
            else
            {
                return 0;
            }
        }
        public string obtenerNombreTipoLibro(int id)
        {
            var obj = lista.FirstOrDefault(t => t.idtipolibro == id);
            if (obj != null)
            {
                return obj.nombretipolibro!;
            }
            else
            {
                return "";
            }
        }

    }
}
