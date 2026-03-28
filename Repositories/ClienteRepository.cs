using SegurosApi.Data;
using SegurosApi.Models;

namespace SegurosApi.Repositories
{
    public class ClienteRepository
    {

        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

        public List<Cliente> ObtenerTodos()
        {
            return _context.Clientes.ToList();
        }

        public Cliente? Obtener(int id)
        {
            return _context.Clientes
                .FirstOrDefault(c => c.Id == id);
        }
      
    }
}
