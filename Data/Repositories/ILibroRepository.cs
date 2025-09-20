using EFWebAppiLibros.Dats.Models;

namespace EFWebAppiLibros.Dats.Repositories
{
    public interface ILibroRepository
    {   //Mi interfaz luego crear clase libro repository
        void Create(Libro libro);
        void Update(Libro libro);
        void Delete(int id);

        List<Libro> GetAll();
        List<Libro> GetById(int id);

    }
}
