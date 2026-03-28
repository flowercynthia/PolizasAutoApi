using Azure.Core;
using Microsoft.EntityFrameworkCore;
using SegurosApi.Data;
using SegurosApi.DTOs;
using SegurosApi.Models;
using SegurosApi.Services;

namespace SegurosApi.Repositories
{
    public class PolizaRepository
    {

        private readonly AppDbContext _context;  

        public PolizaRepository(AppDbContext context)
        {
            _context = context;
        }


        // Clientes
        public Cliente? ObtenerCliente(int id) => _context.Clientes.Find(id);

      
        // Vehículos
        public void GuardarVehiculo(Vehiculo vehiculo)
        {
            _context.Vehiculos.Add(vehiculo);
            _context.SaveChanges();
        }

        // Pólizas
        public void GuardarPoliza(Poliza poliza)
        {
            _context.Polizas.Add(poliza);
            _context.SaveChanges();
        }


        public void GuardarPolizaCoberturas(List<PolizaCobertura> coberturas)
        {
            _context.PolizaCoberturas.AddRange(coberturas);
            _context.SaveChanges();
        }


        public string? ObtenerUltimoNumeroPoliza()
        {
            return _context.Polizas
                .OrderByDescending(p => p.Id)
                .Select(p => p.NumeroPoliza)
                .FirstOrDefault();
        }


        // Consultas

        // Valida si el vehículo ya tiene póliza vigente
        public bool VehiculoTienePolizaVigente(string placa)
        {
            var hoy = DateTime.Now.Date;
            return _context.Polizas.Where(p => p.Vehiculo != null)
                                   .Any(p => p.Vehiculo!.Placa == placa &&
                                    p.FechaFin >= DateTime.Now.Date);
        }

        public Poliza? ObtenerPorId(int id)
        {
            return _context.Polizas
                .Include(p => p.Vehiculo)
                .Include(p => p.PolizaCoberturas)
                .FirstOrDefault(p => p.Id == id);
        }

        public Poliza? ObtenerDetalle(int id)
        {
            return _context.Polizas
                .Include(p => p.Cliente)
                .Include(p => p.Vehiculo)
                .Include(p => p.PolizaCoberturas)
                    .ThenInclude(pc => pc.Cobertura)
                .FirstOrDefault(p => p.Id == id);
        }

        public List<Poliza> ObtenerTodas()
        {
            return _context.Polizas
                .Include(p => p.Cliente)
                .Include(p => p.Vehiculo)
                .ToList();
        }

            
}
}
