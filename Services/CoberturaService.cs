using Microsoft.EntityFrameworkCore;
using SegurosApi.Data;
using SegurosApi.Models;
using SegurosApi.Repositories;

namespace SegurosApi.Services
{
    public class CoberturaService
    {
        private readonly CoberturaRepository _repo;

        public CoberturaService(CoberturaRepository repo)
        {
            _repo = repo;
        }


        public List<Cobertura> ObtenerTodas()
        {
            return _repo.ObtenerTodas();
        }

        public List<Cobertura> Obtener(List<int> ids)
        {
            var coberturas = _repo.Obtener(ids);

            if (ids == null || !ids.Any())
                throw new Exception("Debe enviar coberturas");

            if (!coberturas.Any())
                throw new Exception("Coberturas no válidas");

            return coberturas;
        }

    }
}
