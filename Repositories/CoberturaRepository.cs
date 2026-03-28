using Microsoft.EntityFrameworkCore;
using SegurosApi.Data;
using SegurosApi.Models;

namespace SegurosApi.Repositories
{
    public class CoberturaRepository
    {
        private readonly AppDbContext _context;

        public CoberturaRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Cobertura> ObtenerTodas()
        {
            return _context.Coberturas.ToList();
        }

        public List<Cobertura> Obtener(List<int> ids)
        {
            return _context.Coberturas
                .Where(c => ids.Contains(c.Id))
                .ToList();
        }
    
}
}
