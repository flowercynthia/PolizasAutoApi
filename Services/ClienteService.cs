using Microsoft.EntityFrameworkCore;
using SegurosApi.Data;
using SegurosApi.DTOs;
using SegurosApi.Models;
using SegurosApi.Repositories;

namespace SegurosApi.Services
{
    public class ClienteService
    {
        private readonly ClienteRepository _repo;

        public ClienteService(ClienteRepository repo)
        {
            _repo = repo;
        }


        public ClienteResponse? Obtener(int id)
        {
            var cliente = _repo.Obtener(id);

            if (cliente == null)
                return null;


            return new ClienteResponse
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                Identificacion = cliente.Identificacion,
                Direccion = cliente.Direccion ?? "",
                Telefono = cliente.Telefono ?? "",
                Celular = cliente.Celular ?? "",
                Correo = cliente.Correo
            };
        }
        public List<ClienteResponse> ObtenerTodos()
        {
            var clientes = _repo.ObtenerTodos();

            return clientes.Select(c => new ClienteResponse
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Identificacion = c.Identificacion,
                Direccion = c.Direccion ?? "",
                Telefono = c.Telefono ?? "",
                Celular = c.Celular ?? "",
                Correo = c.Correo
            }).ToList();

        }

       
    }
}
